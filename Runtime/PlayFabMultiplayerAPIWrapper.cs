using System.Threading.Tasks;
using PlayFab;
using PlayFab.MultiplayerModels;
using ThomasBrown.PlayFab;

namespace BreakstepStudios.Scripts.Runtime.PlayFab
{
    public static class PlayFabMultiplayerAPIWrapper
    {
        /// <inheritdoc cref="PlayFabMultiplayerAPI.CreateMatchmakingTicket"/>
        public static Task<PlayFabCommonResponse<CreateMatchmakingTicketResult>> CreateMatchmakingTicketAsync(CreateMatchmakingTicketRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<CreateMatchmakingTicketResult>>();
            PlayFabMultiplayerAPI.CreateMatchmakingTicket(request,
                (result) =>
                {
                    taskCompletionSource.SetResult(new PlayFabCommonResponse<CreateMatchmakingTicketResult>(result, null));
                },
                (error) =>
                {
                    taskCompletionSource.SetResult(new PlayFabCommonResponse<CreateMatchmakingTicketResult>(null, error));
                }
            );
            return taskCompletionSource.Task;
        }

        /// <inheritdoc cref="PlayFabMultiplayerAPI.GetMatchmakingTicket"/>
        public static Task<PlayFabCommonResponse<GetMatchmakingTicketResult>> GetMatchmakingTicketAsync(GetMatchmakingTicketRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<GetMatchmakingTicketResult>>();
            PlayFabMultiplayerAPI.GetMatchmakingTicket(request,
                (result) =>
                {
                    taskCompletionSource.SetResult(new PlayFabCommonResponse<GetMatchmakingTicketResult>(result, null));
                },
                (error) =>
                {
                    taskCompletionSource.SetResult(new PlayFabCommonResponse<GetMatchmakingTicketResult>(null, error));
                }
            );
            return taskCompletionSource.Task;
        }

        /// <inheritdoc cref="PlayFabMultiplayerAPI.GetMatch"/>
        public static Task<PlayFabCommonResponse<GetMatchResult>> GetMatchAsync(GetMatchRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<GetMatchResult>>();
            PlayFabMultiplayerAPI.GetMatch(request,
                (result) =>
                {
                    taskCompletionSource.SetResult(new PlayFabCommonResponse<GetMatchResult>(result, null));
                },
                (error) =>
                {
                    taskCompletionSource.SetResult(new PlayFabCommonResponse<GetMatchResult>(null, error));
                }
            );
            return taskCompletionSource.Task;
        }

        /// <inheritdoc cref="PlayFabMultiplayerAPI.CancelMatchmakingTicket"/>
        public static Task<PlayFabCommonResponse<CancelMatchmakingTicketResult>> CancelMatchmakingTicketAsync(CancelMatchmakingTicketRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<CancelMatchmakingTicketResult>>();
            PlayFabMultiplayerAPI.CancelMatchmakingTicket(request,
                (result) =>
                {
                    taskCompletionSource.SetResult(new PlayFabCommonResponse<CancelMatchmakingTicketResult>(result, null));
                },
                (error) =>
                {
                    taskCompletionSource.SetResult(new PlayFabCommonResponse<CancelMatchmakingTicketResult>(null, error));
                }
            );
            return taskCompletionSource.Task;
        }

        /// <inheritdoc cref="PlayFabMultiplayerAPI.ListMatchmakingTicketsForPlayer"/>
        public static Task<PlayFabCommonResponse<ListMatchmakingTicketsForPlayerResult>> ListMatchmakingTicketsForPlayerAsync(ListMatchmakingTicketsForPlayerRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<ListMatchmakingTicketsForPlayerResult>>();
            PlayFabMultiplayerAPI.ListMatchmakingTicketsForPlayer(request,
                (result) =>
                {
                    taskCompletionSource.SetResult(new PlayFabCommonResponse<ListMatchmakingTicketsForPlayerResult>(result, null));
                },
                (error) =>
                {
                    taskCompletionSource.SetResult(new PlayFabCommonResponse<ListMatchmakingTicketsForPlayerResult>(null, error));
                }
            );
            return taskCompletionSource.Task;
        }

        /// <inheritdoc cref="PlayFabMultiplayerAPI.CancelAllMatchmakingTicketsForPlayer"/>
        public static Task<PlayFabCommonResponse<CancelAllMatchmakingTicketsForPlayerResult>> CancelAllMatchmakingTicketsForPlayerAsync(CancelAllMatchmakingTicketsForPlayerRequest request)
        {
            var taskCompletionSource = new TaskCompletionSource<PlayFabCommonResponse<CancelAllMatchmakingTicketsForPlayerResult>>();
            PlayFabMultiplayerAPI.CancelAllMatchmakingTicketsForPlayer(request,
                (result) =>
                {
                    taskCompletionSource.SetResult(new PlayFabCommonResponse<CancelAllMatchmakingTicketsForPlayerResult>(result, null));
                },
                (error) =>
                {
                    taskCompletionSource.SetResult(new PlayFabCommonResponse<CancelAllMatchmakingTicketsForPlayerResult>(null, error));
                }
            );
            return taskCompletionSource.Task;
        }
    }
}
