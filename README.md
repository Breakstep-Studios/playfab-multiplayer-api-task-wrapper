# PlayFab Multiplayer API Task Wrapper

Converts selected callbacks from the standalone PlayFab Unity SDK's
`PlayFabMultiplayerAPI` into awaitable tasks. Follows the same pattern as
[PlayFab Client API Task Wrapper](https://github.com/Breakstep-Studios/playfab-client-api-task-wrapper).

This is only a callback-to-task adapter. It does not manage matchmaking states,
polling, retries, authentication, or automatic ticket cleanup. It is not the native
PlayFab Multiplayer client SDK or the Unified v2 SDK.

## Installation

Install the standalone [PlayFab Unity SDK](https://github.com/PlayFab/UnitySDK)
first, with the entity and static APIs enabled. For WebGL, use its
`UnityWebRequest` transport.

Add both wrappers to your Unity project's `Packages/manifest.json` dependencies:

```json
{
    "dependencies": {
        "com.breakstepstudios.playfab-client-api-task-wrapper": "https://github.com/Breakstep-Studios/playfab-client-api-task-wrapper.git#release",
        "com.breakstepstudios.playfab-multiplayer-api-task-wrapper": "https://github.com/Breakstep-Studios/playfab-multiplayer-api-task-wrapper.git#v0.1.0"
    }
}
```

Merge these entries into your existing dependencies; do not replace the entire
manifest. The client wrapper supplies the shared `PlayFabCommonResponse<T>` type,
so it must also be installed. No additional PlayFab SDK copy is bundled here.

## Included methods

- `CreateMatchmakingTicketAsync`
- `GetMatchmakingTicketAsync`
- `GetMatchAsync`
- `CancelMatchmakingTicketAsync`
- `ListMatchmakingTicketsForPlayerAsync`
- `CancelAllMatchmakingTicketsForPlayerAsync`

Each takes the corresponding PlayFab request object and returns
`Task<PlayFabCommonResponse<T>>`. Additional API methods can be added as needed.

## Usage

After authenticating with PlayFab and obtaining an entity token:

```csharp
using System.Threading.Tasks;
using BreakstepStudios.Scripts.Runtime.PlayFab;
using PlayFab.MultiplayerModels;

public async Task<string> GetTicketStatusAsync(string queueName, string ticketId)
{
    var response = await PlayFabMultiplayerAPIWrapper.GetMatchmakingTicketAsync(
        new GetMatchmakingTicketRequest
        {
            QueueName = queueName,
            TicketId = ticketId
        });

    if (response.ContainsError)
    {
        UnityEngine.Debug.LogError(response.Error.GenerateErrorReport());
        return null;
    }

    return response.Result.Status;
}
```

## Behavior

- The original request object is passed directly to PlayFab, including any
  request-specific authentication context.
- Success callbacks complete the task with `Result` set and `Error` null.
- Error callbacks complete the task with `Error` set and `Result` null; they do not
  fault the task. Check `ContainsError`, just as with the client wrapper.
- Synchronous SDK exceptions propagate from the method unchanged.
- There is no `CancellationToken` or implicit remote cancellation. To cancel a
  ticket, explicitly call `CancelMatchmakingTicketAsync`.

The package has no NodeCanvas, UniTask, or game-specific dependencies.
