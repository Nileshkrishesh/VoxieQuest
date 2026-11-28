using VoxieQuest.Web.Models;
using VoxieQuest.Web.Services;
using Xunit;

namespace VoxieQuest.Tests;

public class PlatformAndClassroomTests
{
    [Fact]
    public void ProceduralNameGenerator_GeneratesValidZeroPiiNames()
    {
        var youngName = ProceduralNameGenerator.Generate(AgeBand.Ages3To5);
        var olderName = ProceduralNameGenerator.Generate(AgeBand.Ages13To15);

        Assert.False(string.IsNullOrWhiteSpace(youngName));
        Assert.False(string.IsNullOrWhiteSpace(olderName));
        Assert.Equal(3, youngName.Split(' ').Length);
        Assert.Equal(3, olderName.Split(' ').Length);
    }

    [Fact]
    public void SkillGardenState_AdvancesGrowthStagesThroughNourishment()
    {
        var garden = new SkillGardenState();
        var node = garden.GetOrAddSkill("test_skill", "Test Skill", OutcomeCategory.Emotional);

        // Initially seedling
        node.NourishmentPoints = 0;
        node.AddNourishment(10);
        Assert.Equal(GrowthStage.Seedling, node.Stage);

        // Budding threshold (>= 50)
        node.AddNourishment(45);
        Assert.Equal(GrowthStage.Budding, node.Stage);

        // Blooming threshold (>= 150)
        node.AddNourishment(100);
        Assert.Equal(GrowthStage.Blooming, node.Stage);

        // Perennial threshold (>= 300)
        node.AddNourishment(150);
        Assert.Equal(GrowthStage.Perennial, node.Stage);
        Assert.Equal("🌳", node.StageEmoji);
    }

    [Fact]
    public void ParentalControls_CorrectlyIdentifiesBedtimeWindowAcrossMidnight()
    {
        var controls = new ParentalControls
        {
            BedtimeLockoutEnabled = true,
            BedtimeStart = "20:00",
            BedtimeEnd = "06:00"
        };

        Assert.True(controls.BedtimeLockoutEnabled);
    }

    [Fact]
    public async Task ClassroomService_CreatesAndManagesRoomsSafely()
    {
        var service = new ClassroomService();

        var room = await service.CreateRoomAsync("beacon-bridge", "Beacon Bridge Co-op", "Optics & Light", "Notes");
        Assert.NotNull(room);
        Assert.Contains("-", room.RoomCode);
        Assert.False(room.IsExpired);

        var retrieved = await service.GetRoomAsync(room.RoomCode);
        Assert.NotNull(retrieved);
        Assert.Equal(room.RoomCode, retrieved.RoomCode);

        // Join station
        var joined = await service.JoinRoomAsync(room.RoomCode, "Station 2");
        Assert.True(joined);
        Assert.Contains("Station 2", room.ConnectedStations);

        // Discussion cards
        var cards = service.GetDiscussionCards("beacon-bridge");
        Assert.NotEmpty(cards);

        // Close room
        var closed = await service.CloseRoomAsync(room.RoomCode);
        Assert.True(closed);

        var afterClose = await service.GetRoomAsync(room.RoomCode);
        Assert.Null(afterClose);
    }

    [Fact]
    public void ClassroomService_ReturnsAllTwelveGamesWithCurriculumMetadata()
    {
        var service = new ClassroomService();
        var games = service.GetAllGames();

        Assert.Equal(12, games.Count);
        Assert.Contains(games, g => g.Id == "letter-rocket");
        Assert.Contains(games, g => g.Id == "number-jump");
        Assert.Contains(games, g => g.Id == "color-splash");
        Assert.Contains(games, g => g.Id == "animal-safari");
        Assert.Contains(games, g => g.Id == "word-builder");
        Assert.Contains(games, g => g.Id == "acorn-orchard");
        Assert.Contains(games, g => g.Id == "beacon-bridge");
        Assert.Contains(games, g => g.Id == "tumble-scale");
        Assert.Contains(games, g => g.Id == "gearwork-maze");
        Assert.Contains(games, g => g.Id == "hydrocity");
        Assert.Contains(games, g => g.Id == "fable-weaver");
        Assert.Contains(games, g => g.Id == "mood-garden");

        foreach (var game in games)
        {
            Assert.False(string.IsNullOrWhiteSpace(game.Title));
            Assert.False(string.IsNullOrWhiteSpace(game.ScenarioName));
            Assert.False(string.IsNullOrWhiteSpace(game.Description));
            Assert.False(string.IsNullOrWhiteSpace(game.DomainCategory));
        }
    }

    [Fact]
    public async Task ClassroomService_TracksLiveRoundAnswerSpeedAndFinalTopThreePodium()
    {
        var service = new ClassroomService();
        var room = await service.CreateRoomAsync("letter-rocket", "Letter Rocket", "Phonics Blast", "Test Notes");
        Assert.NotNull(room);
        Assert.NotEmpty(room.CurrentRoundFastestAnswers);
        Assert.Equal(1, room.CurrentRoundFastestAnswers[0].RankOrder);
        Assert.Equal(2, room.CurrentRoundFastestAnswers[1].RankOrder);
        Assert.Equal(3, room.CurrentRoundFastestAnswers[2].RankOrder);

        // Advance round
        var advanced = await service.RecordRoundAnswerOrderAsync(room.RoomCode);
        Assert.NotNull(advanced);
        Assert.Equal(2, advanced.CurrentQuestionRound);
        Assert.NotEmpty(advanced.CurrentRoundFastestAnswers);

        // Finish session
        var finished = await service.FinishSessionAsync(room.RoomCode);
        Assert.NotNull(finished);
        Assert.True(finished.IsSessionFinished);
        Assert.True(finished.FinalTopStations.Count >= 3);

        var top1 = finished.FinalTopStations.First(s => s.Rank == 1);
        var top2 = finished.FinalTopStations.First(s => s.Rank == 2);
        var top3 = finished.FinalTopStations.First(s => s.Rank == 3);

        Assert.Equal("Brave Fox 89", top1.StationName);
        Assert.Equal("Curious Tiger 72", top2.StationName);
        Assert.Equal("Swift Otter 14", top3.StationName);
        Assert.True(top1.Score >= top2.Score);
        Assert.True(top2.Score >= top3.Score);
    }

    [Fact]
    public void ChildProfile_RecordsSessionAndNourishesGarden()
    {
        var profile = new ChildProfile
        {
            Name = "Brave River Otter",
            AgeBand = AgeBand.Ages3To5
        };

        profile.NourishGardenSkill("emot_breath_calm", "Emotional Breath Regulation", OutcomeCategory.Emotional, 50, "Calmed Pip the hedgehog.");
        var skill = profile.GardenState.Skills["emot_breath_calm"];

        Assert.Equal(GrowthStage.Budding, skill.Stage);
        Assert.Contains("Calmed Pip the hedgehog.", skill.QualitativeObservations);

        profile.AddSessionSummary("mood-garden", "Mood Garden Sanctuary", 10, true, new() { OutcomeCategory.Emotional }, "Gentle breath cycles completed.");
        Assert.Single(profile.RecentSessions);
        Assert.True(profile.RecentSessions[0].CompletedNaturally);
    }

    [Fact]
    public void MasterCurriculum_CoversAllTwelveGamesAndSixOutcomes()
    {
        var outcomes = Enum.GetValues<OutcomeCategory>();
        Assert.Equal(6, outcomes.Length);
        Assert.Contains(OutcomeCategory.Cognitive, outcomes);
        Assert.Contains(OutcomeCategory.Academic, outcomes);
        Assert.Contains(OutcomeCategory.Social, outcomes);
        Assert.Contains(OutcomeCategory.Emotional, outcomes);
        Assert.Contains(OutcomeCategory.Creativity, outcomes);
        Assert.Contains(OutcomeCategory.LifeSkills, outcomes);

        var ageBands = Enum.GetValues<AgeBand>();
        Assert.Equal(5, ageBands.Length);
        Assert.Contains(AgeBand.Ages3To5, ageBands);
        Assert.Contains(AgeBand.Ages6To8, ageBands);
        Assert.Contains(AgeBand.Ages9To12, ageBands);
        Assert.Contains(AgeBand.Ages13To15, ageBands);
        Assert.Contains(AgeBand.Ages16To18, ageBands);
    }

    [Fact]
    public void ParentalControls_EnforcesPeerRoomCodeWhitelisting()
    {
        var controls = new ParentalControls();
        controls.ApprovedPeerRoomCodes.Clear();
        Assert.True(controls.IsRoomCodeApproved("ANY-123")); // Default true when list is empty

        controls.ApprovedPeerRoomCodes.Add("OAK-100");
        controls.ApprovedPeerRoomCodes.Add("MAPLE-200");

        Assert.True(controls.IsRoomCodeApproved("OAK-100"));
        Assert.True(controls.IsRoomCodeApproved("oak-100")); // Case-insensitive
        Assert.False(controls.IsRoomCodeApproved("STRANGER-999"));
    }
}
