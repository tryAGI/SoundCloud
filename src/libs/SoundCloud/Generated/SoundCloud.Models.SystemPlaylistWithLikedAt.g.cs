#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace SoundCloud
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct SystemPlaylistWithLikedAt : global::System.IEquatable<SystemPlaylistWithLikedAt>
    {
        /// <summary>
        /// SoundCloud system playlist object (e.g. track station, artist station).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::SoundCloud.SystemPlaylistWithLikedAtVariant1? SystemPlaylistWithLikedAtVariant1 { get; init; }
#else
        public global::SoundCloud.SystemPlaylistWithLikedAtVariant1? SystemPlaylistWithLikedAtVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SystemPlaylistWithLikedAtVariant1))]
#endif
        public bool IsSystemPlaylistWithLikedAtVariant1 => SystemPlaylistWithLikedAtVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSystemPlaylistWithLikedAtVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::SoundCloud.SystemPlaylistWithLikedAtVariant1? value)
        {
            value = SystemPlaylistWithLikedAtVariant1;
            return IsSystemPlaylistWithLikedAtVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.SystemPlaylistWithLikedAtVariant1 PickSystemPlaylistWithLikedAtVariant1() => SystemPlaylistWithLikedAtVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SystemPlaylistWithLikedAtVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::SoundCloud.SystemPlaylistWithLikedAtVariant2? SystemPlaylistWithLikedAtVariant2 { get; init; }
#else
        public global::SoundCloud.SystemPlaylistWithLikedAtVariant2? SystemPlaylistWithLikedAtVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SystemPlaylistWithLikedAtVariant2))]
#endif
        public bool IsSystemPlaylistWithLikedAtVariant2 => SystemPlaylistWithLikedAtVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSystemPlaylistWithLikedAtVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::SoundCloud.SystemPlaylistWithLikedAtVariant2? value)
        {
            value = SystemPlaylistWithLikedAtVariant2;
            return IsSystemPlaylistWithLikedAtVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.SystemPlaylistWithLikedAtVariant2 PickSystemPlaylistWithLikedAtVariant2() => SystemPlaylistWithLikedAtVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SystemPlaylistWithLikedAtVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator SystemPlaylistWithLikedAt(global::SoundCloud.SystemPlaylistWithLikedAtVariant1 value) => new SystemPlaylistWithLikedAt((global::SoundCloud.SystemPlaylistWithLikedAtVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::SoundCloud.SystemPlaylistWithLikedAtVariant1?(SystemPlaylistWithLikedAt @this) => @this.SystemPlaylistWithLikedAtVariant1;

        /// <summary>
        ///
        /// </summary>
        public SystemPlaylistWithLikedAt(global::SoundCloud.SystemPlaylistWithLikedAtVariant1? value)
        {
            SystemPlaylistWithLikedAtVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SystemPlaylistWithLikedAt FromSystemPlaylistWithLikedAtVariant1(global::SoundCloud.SystemPlaylistWithLikedAtVariant1? value) => new SystemPlaylistWithLikedAt(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator SystemPlaylistWithLikedAt(global::SoundCloud.SystemPlaylistWithLikedAtVariant2 value) => new SystemPlaylistWithLikedAt((global::SoundCloud.SystemPlaylistWithLikedAtVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::SoundCloud.SystemPlaylistWithLikedAtVariant2?(SystemPlaylistWithLikedAt @this) => @this.SystemPlaylistWithLikedAtVariant2;

        /// <summary>
        ///
        /// </summary>
        public SystemPlaylistWithLikedAt(global::SoundCloud.SystemPlaylistWithLikedAtVariant2? value)
        {
            SystemPlaylistWithLikedAtVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SystemPlaylistWithLikedAt FromSystemPlaylistWithLikedAtVariant2(global::SoundCloud.SystemPlaylistWithLikedAtVariant2? value) => new SystemPlaylistWithLikedAt(value);

        /// <summary>
        ///
        /// </summary>
        public SystemPlaylistWithLikedAt(
            global::SoundCloud.SystemPlaylistWithLikedAtVariant1? systemPlaylistWithLikedAtVariant1,
            global::SoundCloud.SystemPlaylistWithLikedAtVariant2? systemPlaylistWithLikedAtVariant2
            )
        {
            SystemPlaylistWithLikedAtVariant1 = systemPlaylistWithLikedAtVariant1;
            SystemPlaylistWithLikedAtVariant2 = systemPlaylistWithLikedAtVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            SystemPlaylistWithLikedAtVariant2 as object ??
            SystemPlaylistWithLikedAtVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            SystemPlaylistWithLikedAtVariant1?.ToString() ??
            SystemPlaylistWithLikedAtVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSystemPlaylistWithLikedAtVariant1 && IsSystemPlaylistWithLikedAtVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::SoundCloud.SystemPlaylistWithLikedAtVariant1, TResult>? systemPlaylistWithLikedAtVariant1 = null,
            global::System.Func<global::SoundCloud.SystemPlaylistWithLikedAtVariant2, TResult>? systemPlaylistWithLikedAtVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SystemPlaylistWithLikedAtVariant1 is { } __value0 && systemPlaylistWithLikedAtVariant1 != null)
            {
                return systemPlaylistWithLikedAtVariant1(__value0);
            }
            else if (SystemPlaylistWithLikedAtVariant2 is { } __value1 && systemPlaylistWithLikedAtVariant2 != null)
            {
                return systemPlaylistWithLikedAtVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::SoundCloud.SystemPlaylistWithLikedAtVariant1>? systemPlaylistWithLikedAtVariant1 = null,

            global::System.Action<global::SoundCloud.SystemPlaylistWithLikedAtVariant2>? systemPlaylistWithLikedAtVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SystemPlaylistWithLikedAtVariant1 is { } __value0)
            {
                systemPlaylistWithLikedAtVariant1?.Invoke(__value0);
            }
            else if (SystemPlaylistWithLikedAtVariant2 is { } __value1)
            {
                systemPlaylistWithLikedAtVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::SoundCloud.SystemPlaylistWithLikedAtVariant1>? systemPlaylistWithLikedAtVariant1 = null,
            global::System.Action<global::SoundCloud.SystemPlaylistWithLikedAtVariant2>? systemPlaylistWithLikedAtVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SystemPlaylistWithLikedAtVariant1 is { } __value0)
            {
                systemPlaylistWithLikedAtVariant1?.Invoke(__value0);
            }
            else if (SystemPlaylistWithLikedAtVariant2 is { } __value1)
            {
                systemPlaylistWithLikedAtVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                SystemPlaylistWithLikedAtVariant1,
                typeof(global::SoundCloud.SystemPlaylistWithLikedAtVariant1),
                SystemPlaylistWithLikedAtVariant2,
                typeof(global::SoundCloud.SystemPlaylistWithLikedAtVariant2),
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
        public bool Equals(SystemPlaylistWithLikedAt other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::SoundCloud.SystemPlaylistWithLikedAtVariant1?>.Default.Equals(SystemPlaylistWithLikedAtVariant1, other.SystemPlaylistWithLikedAtVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::SoundCloud.SystemPlaylistWithLikedAtVariant2?>.Default.Equals(SystemPlaylistWithLikedAtVariant2, other.SystemPlaylistWithLikedAtVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(SystemPlaylistWithLikedAt obj1, SystemPlaylistWithLikedAt obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<SystemPlaylistWithLikedAt>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(SystemPlaylistWithLikedAt obj1, SystemPlaylistWithLikedAt obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is SystemPlaylistWithLikedAt o && Equals(o);
        }
    }
}
