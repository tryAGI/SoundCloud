#nullable enable

namespace SoundCloud
{
    public partial interface IUsersClient
    {
        /// <summary>
        /// Returns a list of user's liked tracks.
        /// </summary>
        /// <param name="userUrn"></param>
        /// <param name="access">
        /// Default Value: playable,preview
        /// </param>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="linkedPartitioning"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SoundCloud.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::SoundCloud.LikesTracks> ReturnsAListOfUsersLikedTracksAsync(
            string userUrn,
            global::System.Collections.Generic.IList<global::SoundCloud.GetUsersLikesTracksAcces>? access = default,
            int? limit = default,
            bool? linkedPartitioning = default,
            global::SoundCloud.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Returns a list of user's liked tracks.
        /// </summary>
        /// <param name="userUrn"></param>
        /// <param name="access">
        /// Default Value: playable,preview
        /// </param>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="linkedPartitioning"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::SoundCloud.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::SoundCloud.AutoSDKHttpResponse<global::SoundCloud.LikesTracks>> ReturnsAListOfUsersLikedTracksAsResponseAsync(
            string userUrn,
            global::System.Collections.Generic.IList<global::SoundCloud.GetUsersLikesTracksAcces>? access = default,
            int? limit = default,
            bool? linkedPartitioning = default,
            global::SoundCloud.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}