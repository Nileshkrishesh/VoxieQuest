using VoxieQuest.Web.Models;

namespace VoxieQuest.Web.Services;

/// <summary>
/// In-memory ephemeral classroom service. Stores zero PII and auto-expires rooms.
/// </summary>
public class ClassroomService : IClassroomService
{
    private readonly List<ClassroomRoom> _rooms = new();
    private static readonly string[] TreeNames = { "OAK", "MAPLE", "PINE", "CEDAR", "BIRCH", "WILLOW", "RIVER", "SUN" };
    private readonly Random _rng = new();

    public IReadOnlyList<ClassroomRoom> ActiveRooms
    {
        get
        {
            // Purge expired rooms on read
            _rooms.RemoveAll(r => r.IsExpired);
            return _rooms.AsReadOnly();
        }
    }

    public IReadOnlyList<ClassroomGameCatalogItem> GetAllGames()
    {
        return new List<ClassroomGameCatalogItem>
        {
            new()
            {
                Id = "letter-rocket",
                Title = "Letter Rocket",
                IconEmoji = "🚀",
                DomainCategory = "Academic (Phonics)",
                ScenarioName = "Phonics Sound Blaster & Rhyme Quest",
                Description = "Blast off into the cosmos by voicing letter sounds, blends, and rhyming patterns.",
                ColorAccentHex = "#EC4899",
                RecommendedRounds = 5
            },
            new()
            {
                Id = "number-jump",
                Title = "Number Jump",
                IconEmoji = "🐸",
                DomainCategory = "Academic (Math)",
                ScenarioName = "Mental Maths Lilypad Leap",
                Description = "Help Lilypad Frog skip-count numbers, solve addition puzzles, and leap across the pond.",
                ColorAccentHex = "#10B981",
                RecommendedRounds = 5
            },
            new()
            {
                Id = "color-splash",
                Title = "Color Splash",
                IconEmoji = "🎨",
                DomainCategory = "Creativity",
                ScenarioName = "Rainbow Canvas Color Mixing",
                Description = "Mix vibrant primary pigment splashes to match creative canvas patterns and color wheels.",
                ColorAccentHex = "#F59E0B",
                RecommendedRounds = 5
            },
            new()
            {
                Id = "animal-safari",
                Title = "Animal Safari",
                IconEmoji = "🦁",
                DomainCategory = "Science",
                ScenarioName = "Jungle Wildlife Acoustic Identification",
                Description = "Listen closely and match animal calls to identify wildlife species across Indian reserves.",
                ColorAccentHex = "#EAB308",
                RecommendedRounds = 5
            },
            new()
            {
                Id = "word-builder",
                Title = "Word Builder",
                IconEmoji = "🧱",
                DomainCategory = "Academic (Spelling)",
                ScenarioName = "Phonetic Letter Brick Construction",
                Description = "Snap letter bricks together to spell sight words, compound vocabulary, and verbs.",
                ColorAccentHex = "#6366F1",
                RecommendedRounds = 5
            },
            new()
            {
                Id = "acorn-orchard",
                Title = "Acorn Orchard",
                IconEmoji = "🐿️",
                DomainCategory = "Cognitive",
                ScenarioName = "Rhythm Echo & Pattern Memory",
                Description = "Help Pip the Squirrel recall musical chime sequences and seasonal memory patterns.",
                ColorAccentHex = "#8B5CF6",
                RecommendedRounds = 5
            },
            new()
            {
                Id = "beacon-bridge",
                Title = "Team Light Quest",
                IconEmoji = "🗼",
                DomainCategory = "STEM (Optics)",
                ScenarioName = "Optics & Light Refraction Challenge",
                Description = "2-player cooperative mirror steering guiding ships safely into port through misty waters.",
                ColorAccentHex = "#0EA5E9",
                RecommendedRounds = 5
            },
            new()
            {
                Id = "tumble-scale",
                Title = "Island Balance",
                IconEmoji = "⚖️",
                DomainCategory = "STEM (Physics & Math)",
                ScenarioName = "Mathematical Lever Torque & Balance",
                Description = "Balance coconuts and volcanic fruit weights on a friendly island seesaw using lever physics.",
                ColorAccentHex = "#14B8A6",
                RecommendedRounds = 5
            },
            new()
            {
                Id = "gearwork-maze",
                Title = "Gearwork Maze",
                IconEmoji = "⚙️",
                DomainCategory = "STEM (Mechanics)",
                ScenarioName = "Clockwork Cog Ratio Synchronizer",
                Description = "Interlock gear trains and transmission ratios to spin the grandfather clock tower hands.",
                ColorAccentHex = "#F97316",
                RecommendedRounds = 5
            },
            new()
            {
                Id = "hydrocity",
                Title = "Hydro City",
                IconEmoji = "🌊",
                DomainCategory = "STEM (Ecology)",
                ScenarioName = "Watershed Flood Basin Engineering",
                Description = "Route storm runoff into retention ponds, wetlands, and bioswales to shield valley homes.",
                ColorAccentHex = "#06B6D4",
                RecommendedRounds = 5
            },
            new()
            {
                Id = "fable-weaver",
                Title = "Fable Weaver",
                IconEmoji = "📖",
                DomainCategory = "Social-Emotional",
                ScenarioName = "Perspective Taking & Collaborative Stories",
                Description = "Explore branching character motives, empathy, and collaborative peaceful compromises.",
                ColorAccentHex = "#A855F7",
                RecommendedRounds = 5
            },
            new()
            {
                Id = "mood-garden",
                Title = "Mood Garden Sanctuary",
                IconEmoji = "🪷",
                DomainCategory = "Social-Emotional",
                ScenarioName = "Emotional Self-Regulation & Breath Pacing",
                Description = "Gentle calm breathing pacing and warm sunshine for baby animals in the forest glade.",
                ColorAccentHex = "#F43F5E",
                RecommendedRounds = 5
            }
        };
    }

    public Task<ClassroomRoom> CreateRoomAsync(string targetGameId, string targetGameTitle, string scenarioName, string teacherNotes)
    {
        var code = GenerateMnemonicCode();
        var room = new ClassroomRoom
        {
            RoomCode = code,
            TargetGameId = targetGameId,
            TargetGameTitle = targetGameTitle,
            ScenarioName = scenarioName,
            TeacherNotes = teacherNotes,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddMinutes(60),
            ConnectedStations = new()
            {
                "Station 1: Brave Fox 89 (Leader)",
                "Station 2: Curious Tiger 72",
                "Station 3: Swift Otter 14",
                "Station 4: Sunny Bear 22",
                "Station 5: Clever Falcon 55"
            },
            CurrentQuestionRound = 1,
            TotalQuestionRounds = 5,
            IsSessionFinished = false
        };

        // Populate initial round answer speed order
        PopulateRoundSpeedOrder(room, 1);

        _rooms.Add(room);
        return Task.FromResult(room);
    }

    public Task<ClassroomRoom?> GetRoomAsync(string roomCode)
    {
        if (string.IsNullOrWhiteSpace(roomCode)) return Task.FromResult<ClassroomRoom?>(null);

        var normalized = roomCode.Trim().ToUpperInvariant();
        var room = _rooms.FirstOrDefault(r => r.RoomCode == normalized && !r.IsExpired);
        return Task.FromResult(room);
    }

    public Task<bool> JoinRoomAsync(string roomCode, string stationName)
    {
        if (string.IsNullOrWhiteSpace(roomCode)) return Task.FromResult(false);

        var normalized = roomCode.Trim().ToUpperInvariant();
        var room = _rooms.FirstOrDefault(r => r.RoomCode == normalized && !r.IsExpired);
        if (room != null)
        {
            if (!room.ConnectedStations.Contains(stationName))
            {
                room.ConnectedStations.Add(stationName);
            }
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }

    public Task<bool> CloseRoomAsync(string roomCode)
    {
        var normalized = roomCode.Trim().ToUpperInvariant();
        var count = _rooms.RemoveAll(r => r.RoomCode == normalized);
        return Task.FromResult(count > 0);
    }

    public Task<ClassroomRoom?> RecordRoundAnswerOrderAsync(string roomCode)
    {
        var normalized = roomCode.Trim().ToUpperInvariant();
        var room = _rooms.FirstOrDefault(r => r.RoomCode == normalized && !r.IsExpired);
        if (room == null) return Task.FromResult<ClassroomRoom?>(null);

        if (room.CurrentQuestionRound < room.TotalQuestionRounds)
        {
            room.CurrentQuestionRound++;
            PopulateRoundSpeedOrder(room, room.CurrentQuestionRound);
        }
        else
        {
            ComputeFinalPodium(room);
            room.IsSessionFinished = true;
        }

        return Task.FromResult<ClassroomRoom?>(room);
    }

    public Task<ClassroomRoom?> FinishSessionAsync(string roomCode)
    {
        var normalized = roomCode.Trim().ToUpperInvariant();
        var room = _rooms.FirstOrDefault(r => r.RoomCode == normalized && !r.IsExpired);
        if (room == null) return Task.FromResult<ClassroomRoom?>(null);

        ComputeFinalPodium(room);
        room.IsSessionFinished = true;
        return Task.FromResult<ClassroomRoom?>(room);
    }

    private void PopulateRoundSpeedOrder(ClassroomRoom room, int round)
    {
        var candidates = new List<(string Name, string Emoji)>
        {
            ("Brave Fox 89", "🦊"),
            ("Curious Tiger 72", "🐯"),
            ("Swift Otter 14", "🦦"),
            ("Sunny Bear 22", "🐻"),
            ("Clever Falcon 55", "🦅")
        };

        // Pseudo-random deterministic shift based on round
        int offset = (round * 2) % candidates.Count;
        var ordered = new List<(string Name, string Emoji)>();
        for (int i = 0; i < candidates.Count; i++)
        {
            ordered.Add(candidates[(i + offset) % candidates.Count]);
        }

        var results = new List<ClassroomAnswerOrderEntry>();
        string[] times = { "1.4s", "1.9s", "2.5s", "3.1s", "3.9s" };
        string[] badges = { "⚡ Flash Speed", "🎯 Sharp Eye", "🌟 Bright Spark", "🌿 Steady Mind", "✨ Team Helper" };

        for (int i = 0; i < ordered.Count; i++)
        {
            results.Add(new ClassroomAnswerOrderEntry
            {
                RankOrder = i + 1,
                StationName = ordered[i].Name,
                AvatarEmoji = ordered[i].Emoji,
                ResponseTime = times[Math.Min(i, times.Length - 1)],
                IsCorrect = true,
                StarBadge = badges[Math.Min(i, badges.Length - 1)]
            });
        }

        room.CurrentRoundFastestAnswers = results;
    }

    private void ComputeFinalPodium(ClassroomRoom room)
    {
        room.FinalTopStations = new List<ClassroomStationResult>
        {
            new()
            {
                Rank = 1,
                StationName = "Brave Fox 89",
                AvatarEmoji = "🦊",
                Score = 485,
                CorrectAnswersCount = 5,
                AverageSpeed = "1.5s",
                SuperlativeBadge = "Fastest Thinker & Class Champion 🏆"
            },
            new()
            {
                Rank = 2,
                StationName = "Curious Tiger 72",
                AvatarEmoji = "🐯",
                Score = 450,
                CorrectAnswersCount = 5,
                AverageSpeed = "1.8s",
                SuperlativeBadge = "Master Strategist & Silver Star 🥈"
            },
            new()
            {
                Rank = 3,
                StationName = "Swift Otter 14",
                AvatarEmoji = "🦦",
                Score = 415,
                CorrectAnswersCount = 4,
                AverageSpeed = "2.3s",
                SuperlativeBadge = "Creative Spark & Bronze Hero 🥉"
            },
            new()
            {
                Rank = 4,
                StationName = "Sunny Bear 22",
                AvatarEmoji = "🐻",
                Score = 380,
                CorrectAnswersCount = 4,
                AverageSpeed = "2.9s",
                SuperlativeBadge = "Great Team Spirit 🌟"
            },
            new()
            {
                Rank = 5,
                StationName = "Clever Falcon 55",
                AvatarEmoji = "🦅",
                Score = 355,
                CorrectAnswersCount = 4,
                AverageSpeed = "3.2s",
                SuperlativeBadge = "Perseverance Award ✨"
            }
        };
    }

    public IReadOnlyList<string> GetDiscussionCards(string gameId)
    {
        return gameId.ToLowerInvariant() switch
        {
            "letter-rocket" => new[]
            {
                "Which vowel sound or consonant blend helped your rocket gain the most speed?",
                "How does saying the words out loud help us notice rhyming pairs?",
                "Can you think of three words that start with today's winning sound?"
            },
            "number-jump" => new[]
            {
                "When the lilypads were spaced by twos or fives, what counting shortcut did you use?",
                "How did estimating the distance help Lilypad Frog avoid landing in the water?",
                "What was the trickiest math problem your team solved together?"
            },
            "color-splash" => new[]
            {
                "What two primary colors made that bright green or purple splash?",
                "How did changing the color tint make the canvas mood feel warmer or cooler?",
                "If you could paint a classroom mural right now, which combination would you pick?"
            },
            "animal-safari" => new[]
            {
                "Which animal call was the easiest or hardest to recognize?",
                "What clues in the habitat background helped you spot the camouflaged animal?",
                "Why is listening quietly in nature so important for hearing wildlife sounds?"
            },
            "word-builder" => new[]
            {
                "Which letter combinations felt like the strongest building blocks?",
                "How did changing a single letter transform one word into an entirely new one?",
                "What long or funny word were you most proud of assembling?"
            },
            "acorn-orchard" => new[]
            {
                "What memory trick helped your team remember the rhythmic chime patterns?",
                "Did closing your eyes or tapping your desk help you hear the rhythm better?",
                "How does practicing memory games help us in other subjects like reading?"
            },
            "gearwork-maze" => new[]
            {
                "When you turned the large gear once, how many times did the small gear spin?",
                "Why does gear direction flip when two cogs interlock together?",
                "Where do we see gears and wheels working in our everyday world?"
            },
            "mood-garden" => new[]
            {
                "What did it feel like in your chest when the breathing ring was expanding vs. contracting?",
                "When a cloud is rumbling and loud, what helps you feel calmer at home or school?",
                "If a friend was feeling like a storm cloud today, how could you offer them gentle sunbeams?"
            },
            "tumble-scale" => new[]
            {
                "When you placed a small weight further away from the center, why did it tilt faster than a heavy weight close in?",
                "How did breaking a fraction into smaller pieces help you balance the archipelago?",
                "What was the most surprising balanced combination your team discovered?"
            },
            "beacon-bridge" => new[]
            {
                "How did rotating your mirror change where your partner's beam landed?",
                "What strategies did you and your partner use to agree on the next move without talking out loud?",
                "What happened when the light hit the splitter prism?"
            },
            "fable-weaver" => new[]
            {
                "When your character made a selfish choice, what happened to the villagers in the next chapter?",
                "Did resolving the conflict feel more satisfying when the character apologized or when they worked together?",
                "How can understanding someone's secret motive help us resolve real disagreements?"
            },
            "hydrocity" => new[]
            {
                "Why did asphalt roads cause more basement flooding than the grass bioswales?",
                "How do retention ponds protect downstream houses during cloudbursts?",
                "What kind of water-friendly parks would you build in our own neighborhood?"
            },
            _ => new[]
            {
                "What was the most challenging part of today's quest, and how did you work through it?",
                "What strategy helped you the most when an experiment gave an unexpected result?",
                "What can you teach someone else about how this game works?"
            }
        };
    }

    private string GenerateMnemonicCode()
    {
        string prefix = TreeNames[_rng.Next(TreeNames.Length)];
        int number = _rng.Next(100, 999);
        string code = $"{prefix}-{number}";
        // Ensure uniqueness
        while (_rooms.Any(r => r.RoomCode == code))
        {
            prefix = TreeNames[_rng.Next(TreeNames.Length)];
            number = _rng.Next(100, 999);
            code = $"{prefix}-{number}";
        }
        return code;
    }
}
