
#nullable enable

namespace SoundCloud
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class FollowersCollectionItemVariant2
    {
        /// <summary>
        /// When the user started following the list owner. Only present when the authenticated user is the list owner on followers list endpoints.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("followed_at")]
        public string? FollowedAt { get; set; }

        /// <summary>
        /// Raw JSON properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, global::System.Text.Json.JsonElement> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, global::System.Text.Json.JsonElement>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FollowersCollectionItemVariant2" /> class.
        /// </summary>
        /// <param name="followedAt">
        /// When the user started following the list owner. Only present when the authenticated user is the list owner on followers list endpoints.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FollowersCollectionItemVariant2(
            string? followedAt)
        {
            this.FollowedAt = followedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FollowersCollectionItemVariant2" /> class.
        /// </summary>
        public FollowersCollectionItemVariant2()
        {
        }

    }
}