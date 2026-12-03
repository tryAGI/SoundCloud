#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace SoundCloud
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct TrackWithLikedAt : global::System.IEquatable<TrackWithLikedAt>
    {
        /// <summary>
        /// Soundcloud Track object.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::SoundCloud.TrackWithLikedAtVariant1? TrackWithLikedAtVariant1 { get; init; }
#else
        public global::SoundCloud.TrackWithLikedAtVariant1? TrackWithLikedAtVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrackWithLikedAtVariant1))]
#endif
        public bool IsTrackWithLikedAtVariant1 => TrackWithLikedAtVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrackWithLikedAtVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::SoundCloud.TrackWithLikedAtVariant1? value)
        {
            value = TrackWithLikedAtVariant1;
            return IsTrackWithLikedAtVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackWithLikedAtVariant1 PickTrackWithLikedAtVariant1() => TrackWithLikedAtVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrackWithLikedAtVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::SoundCloud.TrackWithLikedAtVariant2? TrackWithLikedAtVariant2 { get; init; }
#else
        public global::SoundCloud.TrackWithLikedAtVariant2? TrackWithLikedAtVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrackWithLikedAtVariant2))]
#endif
        public bool IsTrackWithLikedAtVariant2 => TrackWithLikedAtVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrackWithLikedAtVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::SoundCloud.TrackWithLikedAtVariant2? value)
        {
            value = TrackWithLikedAtVariant2;
            return IsTrackWithLikedAtVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackWithLikedAtVariant2 PickTrackWithLikedAtVariant2() => TrackWithLikedAtVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrackWithLikedAtVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator TrackWithLikedAt(global::SoundCloud.TrackWithLikedAtVariant1 value) => new TrackWithLikedAt((global::SoundCloud.TrackWithLikedAtVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::SoundCloud.TrackWithLikedAtVariant1?(TrackWithLikedAt @this) => @this.TrackWithLikedAtVariant1;

        /// <summary>
        ///
        /// </summary>
        public TrackWithLikedAt(global::SoundCloud.TrackWithLikedAtVariant1? value)
        {
            TrackWithLikedAtVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TrackWithLikedAt FromTrackWithLikedAtVariant1(global::SoundCloud.TrackWithLikedAtVariant1? value) => new TrackWithLikedAt(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TrackWithLikedAt(global::SoundCloud.TrackWithLikedAtVariant2 value) => new TrackWithLikedAt((global::SoundCloud.TrackWithLikedAtVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::SoundCloud.TrackWithLikedAtVariant2?(TrackWithLikedAt @this) => @this.TrackWithLikedAtVariant2;

        /// <summary>
        ///
        /// </summary>
        public TrackWithLikedAt(global::SoundCloud.TrackWithLikedAtVariant2? value)
        {
            TrackWithLikedAtVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TrackWithLikedAt FromTrackWithLikedAtVariant2(global::SoundCloud.TrackWithLikedAtVariant2? value) => new TrackWithLikedAt(value);

        /// <summary>
        ///
        /// </summary>
        public TrackWithLikedAt(
            global::SoundCloud.TrackWithLikedAtVariant1? trackWithLikedAtVariant1,
            global::SoundCloud.TrackWithLikedAtVariant2? trackWithLikedAtVariant2
            )
        {
            TrackWithLikedAtVariant1 = trackWithLikedAtVariant1;
            TrackWithLikedAtVariant2 = trackWithLikedAtVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            TrackWithLikedAtVariant2 as object ??
            TrackWithLikedAtVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            TrackWithLikedAtVariant1?.ToString() ??
            TrackWithLikedAtVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsTrackWithLikedAtVariant1 && IsTrackWithLikedAtVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::SoundCloud.TrackWithLikedAtVariant1, TResult>? trackWithLikedAtVariant1 = null,
            global::System.Func<global::SoundCloud.TrackWithLikedAtVariant2, TResult>? trackWithLikedAtVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TrackWithLikedAtVariant1 is { } __value0 && trackWithLikedAtVariant1 != null)
            {
                return trackWithLikedAtVariant1(__value0);
            }
            else if (TrackWithLikedAtVariant2 is { } __value1 && trackWithLikedAtVariant2 != null)
            {
                return trackWithLikedAtVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::SoundCloud.TrackWithLikedAtVariant1>? trackWithLikedAtVariant1 = null,

            global::System.Action<global::SoundCloud.TrackWithLikedAtVariant2>? trackWithLikedAtVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TrackWithLikedAtVariant1 is { } __value0)
            {
                trackWithLikedAtVariant1?.Invoke(__value0);
            }
            else if (TrackWithLikedAtVariant2 is { } __value1)
            {
                trackWithLikedAtVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::SoundCloud.TrackWithLikedAtVariant1>? trackWithLikedAtVariant1 = null,
            global::System.Action<global::SoundCloud.TrackWithLikedAtVariant2>? trackWithLikedAtVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TrackWithLikedAtVariant1 is { } __value0)
            {
                trackWithLikedAtVariant1?.Invoke(__value0);
            }
            else if (TrackWithLikedAtVariant2 is { } __value1)
            {
                trackWithLikedAtVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                TrackWithLikedAtVariant1,
                typeof(global::SoundCloud.TrackWithLikedAtVariant1),
                TrackWithLikedAtVariant2,
                typeof(global::SoundCloud.TrackWithLikedAtVariant2),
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
        public bool Equals(TrackWithLikedAt other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::SoundCloud.TrackWithLikedAtVariant1?>.Default.Equals(TrackWithLikedAtVariant1, other.TrackWithLikedAtVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::SoundCloud.TrackWithLikedAtVariant2?>.Default.Equals(TrackWithLikedAtVariant2, other.TrackWithLikedAtVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(TrackWithLikedAt obj1, TrackWithLikedAt obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<TrackWithLikedAt>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(TrackWithLikedAt obj1, TrackWithLikedAt obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is TrackWithLikedAt o && Equals(o);
        }
    }
}
