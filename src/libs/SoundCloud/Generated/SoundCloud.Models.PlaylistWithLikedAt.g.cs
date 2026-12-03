#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace SoundCloud
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct PlaylistWithLikedAt : global::System.IEquatable<PlaylistWithLikedAt>
    {
        /// <summary>
        /// Soundcloud Playlist Object
        /// </summary>
#if NET6_0_OR_GREATER
        public global::SoundCloud.PlaylistWithLikedAtVariant1? PlaylistWithLikedAtVariant1 { get; init; }
#else
        public global::SoundCloud.PlaylistWithLikedAtVariant1? PlaylistWithLikedAtVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(PlaylistWithLikedAtVariant1))]
#endif
        public bool IsPlaylistWithLikedAtVariant1 => PlaylistWithLikedAtVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPlaylistWithLikedAtVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::SoundCloud.PlaylistWithLikedAtVariant1? value)
        {
            value = PlaylistWithLikedAtVariant1;
            return IsPlaylistWithLikedAtVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.PlaylistWithLikedAtVariant1 PickPlaylistWithLikedAtVariant1() => PlaylistWithLikedAtVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PlaylistWithLikedAtVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::SoundCloud.PlaylistWithLikedAtVariant2? PlaylistWithLikedAtVariant2 { get; init; }
#else
        public global::SoundCloud.PlaylistWithLikedAtVariant2? PlaylistWithLikedAtVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(PlaylistWithLikedAtVariant2))]
#endif
        public bool IsPlaylistWithLikedAtVariant2 => PlaylistWithLikedAtVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPlaylistWithLikedAtVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::SoundCloud.PlaylistWithLikedAtVariant2? value)
        {
            value = PlaylistWithLikedAtVariant2;
            return IsPlaylistWithLikedAtVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.PlaylistWithLikedAtVariant2 PickPlaylistWithLikedAtVariant2() => PlaylistWithLikedAtVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PlaylistWithLikedAtVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator PlaylistWithLikedAt(global::SoundCloud.PlaylistWithLikedAtVariant1 value) => new PlaylistWithLikedAt((global::SoundCloud.PlaylistWithLikedAtVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::SoundCloud.PlaylistWithLikedAtVariant1?(PlaylistWithLikedAt @this) => @this.PlaylistWithLikedAtVariant1;

        /// <summary>
        ///
        /// </summary>
        public PlaylistWithLikedAt(global::SoundCloud.PlaylistWithLikedAtVariant1? value)
        {
            PlaylistWithLikedAtVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PlaylistWithLikedAt FromPlaylistWithLikedAtVariant1(global::SoundCloud.PlaylistWithLikedAtVariant1? value) => new PlaylistWithLikedAt(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PlaylistWithLikedAt(global::SoundCloud.PlaylistWithLikedAtVariant2 value) => new PlaylistWithLikedAt((global::SoundCloud.PlaylistWithLikedAtVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::SoundCloud.PlaylistWithLikedAtVariant2?(PlaylistWithLikedAt @this) => @this.PlaylistWithLikedAtVariant2;

        /// <summary>
        ///
        /// </summary>
        public PlaylistWithLikedAt(global::SoundCloud.PlaylistWithLikedAtVariant2? value)
        {
            PlaylistWithLikedAtVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PlaylistWithLikedAt FromPlaylistWithLikedAtVariant2(global::SoundCloud.PlaylistWithLikedAtVariant2? value) => new PlaylistWithLikedAt(value);

        /// <summary>
        ///
        /// </summary>
        public PlaylistWithLikedAt(
            global::SoundCloud.PlaylistWithLikedAtVariant1? playlistWithLikedAtVariant1,
            global::SoundCloud.PlaylistWithLikedAtVariant2? playlistWithLikedAtVariant2
            )
        {
            PlaylistWithLikedAtVariant1 = playlistWithLikedAtVariant1;
            PlaylistWithLikedAtVariant2 = playlistWithLikedAtVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            PlaylistWithLikedAtVariant2 as object ??
            PlaylistWithLikedAtVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            PlaylistWithLikedAtVariant1?.ToString() ??
            PlaylistWithLikedAtVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsPlaylistWithLikedAtVariant1 && IsPlaylistWithLikedAtVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::SoundCloud.PlaylistWithLikedAtVariant1, TResult>? playlistWithLikedAtVariant1 = null,
            global::System.Func<global::SoundCloud.PlaylistWithLikedAtVariant2, TResult>? playlistWithLikedAtVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (PlaylistWithLikedAtVariant1 is { } __value0 && playlistWithLikedAtVariant1 != null)
            {
                return playlistWithLikedAtVariant1(__value0);
            }
            else if (PlaylistWithLikedAtVariant2 is { } __value1 && playlistWithLikedAtVariant2 != null)
            {
                return playlistWithLikedAtVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::SoundCloud.PlaylistWithLikedAtVariant1>? playlistWithLikedAtVariant1 = null,

            global::System.Action<global::SoundCloud.PlaylistWithLikedAtVariant2>? playlistWithLikedAtVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (PlaylistWithLikedAtVariant1 is { } __value0)
            {
                playlistWithLikedAtVariant1?.Invoke(__value0);
            }
            else if (PlaylistWithLikedAtVariant2 is { } __value1)
            {
                playlistWithLikedAtVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::SoundCloud.PlaylistWithLikedAtVariant1>? playlistWithLikedAtVariant1 = null,
            global::System.Action<global::SoundCloud.PlaylistWithLikedAtVariant2>? playlistWithLikedAtVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (PlaylistWithLikedAtVariant1 is { } __value0)
            {
                playlistWithLikedAtVariant1?.Invoke(__value0);
            }
            else if (PlaylistWithLikedAtVariant2 is { } __value1)
            {
                playlistWithLikedAtVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                PlaylistWithLikedAtVariant1,
                typeof(global::SoundCloud.PlaylistWithLikedAtVariant1),
                PlaylistWithLikedAtVariant2,
                typeof(global::SoundCloud.PlaylistWithLikedAtVariant2),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(PlaylistWithLikedAt other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::SoundCloud.PlaylistWithLikedAtVariant1?>.Default.Equals(PlaylistWithLikedAtVariant1, other.PlaylistWithLikedAtVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::SoundCloud.PlaylistWithLikedAtVariant2?>.Default.Equals(PlaylistWithLikedAtVariant2, other.PlaylistWithLikedAtVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(PlaylistWithLikedAt obj1, PlaylistWithLikedAt obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<PlaylistWithLikedAt>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(PlaylistWithLikedAt obj1, PlaylistWithLikedAt obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is PlaylistWithLikedAt o && Equals(o);
        }
    }
}
