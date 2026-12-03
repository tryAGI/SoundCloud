
#nullable enable

namespace SoundCloud
{
    /// <summary>
    /// Level of access the user (logged in or anonymous) has to the track.<br/>
    ///   * `playable` - user is allowed to listen to a full track.<br/>
    ///   * `preview` - user is allowed to preview a track, meaning a snippet is available<br/>
    ///   * `blocked` - user can only see the metadata of a track, no streaming is possible
    /// </summary>
    public enum TrackWithLikedAtVariant1Access
    {
        /// <summary>
        ///
        /// </summary>
        Blocked,
        /// <summary>
        ///
        /// </summary>
        Playable,
        /// <summary>
        ///
        /// </summary>
        Preview,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TrackWithLikedAtVariant1AccessExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TrackWithLikedAtVariant1Access value)
        {
            return value switch
            {
                TrackWithLikedAtVariant1Access.Blocked => "blocked",
                TrackWithLikedAtVariant1Access.Playable => "playable",
                TrackWithLikedAtVariant1Access.Preview => "preview",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TrackWithLikedAtVariant1Access? ToEnum(string value)
        {
            return value switch
            {
                "blocked" => TrackWithLikedAtVariant1Access.Blocked,
                "playable" => TrackWithLikedAtVariant1Access.Playable,
                "preview" => TrackWithLikedAtVariant1Access.Preview,
                _ => null,
            };
        }
    }
}