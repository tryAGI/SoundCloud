
#nullable enable

namespace SoundCloud
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class LikesSystemPlaylistsCollectionItemVariant2
    {
        /// <summary>
        /// When the user liked the system playlist. Only present when {user} is the logged-in user on likes list endpoints.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("liked_at")]
        public string? LikedAt { get; set; }

        /// <summary>
        /// Raw JSON properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, global::System.Text.Json.JsonElement> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, global::System.Text.Json.JsonElement>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LikesSystemPlaylistsCollectionItemVariant2" /> class.
        /// </summary>
        /// <param name="likedAt">
        /// When the user liked the system playlist. Only present when {user} is the logged-in user on likes list endpoints.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LikesSystemPlaylistsCollectionItemVariant2(
            string? likedAt)
        {
            this.LikedAt = likedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LikesSystemPlaylistsCollectionItemVariant2" /> class.
        /// </summary>
        public LikesSystemPlaylistsCollectionItemVariant2()
        {
        }

    }
}