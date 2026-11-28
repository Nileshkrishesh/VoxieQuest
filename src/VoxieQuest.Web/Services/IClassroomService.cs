using VoxieQuest.Web.Models;

namespace VoxieQuest.Web.Services;

/// <summary>
/// Service managing ephemeral classroom session pods with zero PII and room codes.
/// </summary>
public interface IClassroomService
{
    /// <summary>
    /// Gets all active in-memory classroom rooms created during this session.
    /// </summary>
    IReadOnlyList<ClassroomRoom> ActiveRooms { get; }

    /// <summary>
    /// Generates a new classroom room pod with a mnemonic code (e.g. OAK-742).
    /// </summary>
    Task<ClassroomRoom> CreateRoomAsync(string targetGameId, string targetGameTitle, string scenarioName, string teacherNotes);

    /// <summary>
    /// Finds an active classroom room by its 6-character room code.
    /// </summary>
    Task<ClassroomRoom?> GetRoomAsync(string roomCode);

    /// <summary>
    /// Joins a room pod as a student station.
    /// </summary>
    Task<bool> JoinRoomAsync(string roomCode, string stationName);

    /// <summary>
    /// Closes and permanently disposes of a classroom room pod.
    /// </summary>
    Task<bool> CloseRoomAsync(string roomCode);

    /// <summary>
    /// Generates post-session group discussion debrief cards for the teacher.
    /// </summary>
    IReadOnlyList<string> GetDiscussionCards(string gameId);

    /// <summary>
    /// Gets all 12 available games in Voxie Quest with classroom curriculum metadata.
    /// </summary>
    IReadOnlyList<ClassroomGameCatalogItem> GetAllGames();

    /// <summary>
    /// Generates / simulates the speed order of student answers for the current round (1st, 2nd, 3rd to answer correctly).
    /// </summary>
    Task<ClassroomRoom?> RecordRoundAnswerOrderAsync(string roomCode);

    /// <summary>
    /// Concludes the active classroom session and computes the final Top 3 winners podium.
    /// </summary>
    Task<ClassroomRoom?> FinishSessionAsync(string roomCode);
}
