// VOXIE QUEST - Offline Service Worker (PWA)
// Enables offline play, caching of Blazor WebAssembly assets, and versioned updates

const CACHE_NAME = 'voxie-quest-v2.8.0-live-updates';

const PRECACHE_ASSETS = [
    './',
    'index.html',
    'favicon.png',
    'icon-192.png',
    'manifest.json',
    'css/app.css?v=2.8',
    'css/storybook.css?v=2.8',
    'js/voxieInterop.js?v=2.8',
    'js/voice.js?v=2.8',
    'js/voskInterop.js?v=2.8'
];

// Install: Pre-cache application shell assets
self.addEventListener('install', event => {
    self.skipWaiting();
    event.waitUntil(
        caches.open(CACHE_NAME).then(cache => {
            console.log('[VoxieSW] Pre-caching core application shell...');
            return cache.addAll(PRECACHE_ASSETS).catch(err => {
                console.warn('[VoxieSW] Some precache assets failed to load:', err);
            });
        })
    );
});

// Activate: Clean up older cache versions and take immediate control
self.addEventListener('activate', event => {
    event.waitUntil(
        caches.keys().then(keys => {
            return Promise.all(
                keys.map(key => {
                    if (key !== CACHE_NAME) {
                        console.log('[VoxieSW] Purging outdated cache:', key);
                        return caches.delete(key);
                    }
                })
            );
        }).then(() => self.clients.claim())
    );
});

// Fetch: Network-first for navigation, Cache-first for WebAssembly framework assets
self.addEventListener('fetch', event => {
    const request = event.request;

    // Only intercept GET requests
    if (request.method !== 'GET') return;

    const url = new URL(request.url);

    // On localhost, never intercept or serve stale cache - always fetch directly from local server
    if (url.hostname === 'localhost' || url.hostname === '127.0.0.1') {
        event.respondWith(fetch(request));
        return;
    }

    // 1. Navigation requests (HTML pages) -> Network-First with cache fallback
    if (request.mode === 'navigate') {
        event.respondWith(
            fetch(request)
                .then(response => {
                    if (response && response.status === 200) {
                        const copy = response.clone();
                        caches.open(CACHE_NAME).then(cache => cache.put('index.html', copy));
                    }
                    return response;
                })
                .catch(() => {
                    return caches.match('index.html').then(cached => {
                        return cached || caches.match('./');
                    });
                })
        );
        return;
    }

    // 2. Framework & static assets -> Network-First with cache fallback (always serves latest build when online)
    event.respondWith(
        fetch(request)
            .then(networkResponse => {
                if (networkResponse && networkResponse.status === 200 && url.origin === self.location.origin) {
                    const responseToCache = networkResponse.clone();
                    caches.open(CACHE_NAME).then(cache => {
                        cache.put(request, responseToCache);
                    });
                }
                return networkResponse;
            })
            .catch(() => {
                return caches.match(request);
            })
    );
});
