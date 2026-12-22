#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace SoundCloud
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct UserWithFollowedAt : global::System.IEquatable<UserWithFollowedAt>
    {
        /// <summary>
        /// SoundCloud User object
        /// </summary>
#if NET6_0_OR_GREATER
        public global::SoundCloud.UserWithFollowedAtVariant1? UserWithFollowedAtVariant1 { get; init; }
#else
        public global::SoundCloud.UserWithFollowedAtVariant1? UserWithFollowedAtVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserWithFollowedAtVariant1))]
#endif
        public bool IsUserWithFollowedAtVariant1 => UserWithFollowedAtVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserWithFollowedAtVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::SoundCloud.UserWithFollowedAtVariant1? value)
        {
            value = UserWithFollowedAtVariant1;
            return IsUserWithFollowedAtVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.UserWithFollowedAtVariant1 PickUserWithFollowedAtVariant1() => UserWithFollowedAtVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserWithFollowedAtVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::SoundCloud.UserWithFollowedAtVariant2? UserWithFollowedAtVariant2 { get; init; }
#else
        public global::SoundCloud.UserWithFollowedAtVariant2? UserWithFollowedAtVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserWithFollowedAtVariant2))]
#endif
        public bool IsUserWithFollowedAtVariant2 => UserWithFollowedAtVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserWithFollowedAtVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::SoundCloud.UserWithFollowedAtVariant2? value)
        {
            value = UserWithFollowedAtVariant2;
            return IsUserWithFollowedAtVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.UserWithFollowedAtVariant2 PickUserWithFollowedAtVariant2() => UserWithFollowedAtVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserWithFollowedAtVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator UserWithFollowedAt(global::SoundCloud.UserWithFollowedAtVariant1 value) => new UserWithFollowedAt((global::SoundCloud.UserWithFollowedAtVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::SoundCloud.UserWithFollowedAtVariant1?(UserWithFollowedAt @this) => @this.UserWithFollowedAtVariant1;

        /// <summary>
        ///
        /// </summary>
        public UserWithFollowedAt(global::SoundCloud.UserWithFollowedAtVariant1? value)
        {
            UserWithFollowedAtVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UserWithFollowedAt FromUserWithFollowedAtVariant1(global::SoundCloud.UserWithFollowedAtVariant1? value) => new UserWithFollowedAt(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UserWithFollowedAt(global::SoundCloud.UserWithFollowedAtVariant2 value) => new UserWithFollowedAt((global::SoundCloud.UserWithFollowedAtVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::SoundCloud.UserWithFollowedAtVariant2?(UserWithFollowedAt @this) => @this.UserWithFollowedAtVariant2;

        /// <summary>
        ///
        /// </summary>
        public UserWithFollowedAt(global::SoundCloud.UserWithFollowedAtVariant2? value)
        {
            UserWithFollowedAtVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UserWithFollowedAt FromUserWithFollowedAtVariant2(global::SoundCloud.UserWithFollowedAtVariant2? value) => new UserWithFollowedAt(value);

        /// <summary>
        ///
        /// </summary>
        public UserWithFollowedAt(
            global::SoundCloud.UserWithFollowedAtVariant1? userWithFollowedAtVariant1,
            global::SoundCloud.UserWithFollowedAtVariant2? userWithFollowedAtVariant2
            )
        {
            UserWithFollowedAtVariant1 = userWithFollowedAtVariant1;
            UserWithFollowedAtVariant2 = userWithFollowedAtVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            UserWithFollowedAtVariant2 as object ??
            UserWithFollowedAtVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            UserWithFollowedAtVariant1?.ToString() ??
            UserWithFollowedAtVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsUserWithFollowedAtVariant1 && IsUserWithFollowedAtVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::SoundCloud.UserWithFollowedAtVariant1, TResult>? userWithFollowedAtVariant1 = null,
            global::System.Func<global::SoundCloud.UserWithFollowedAtVariant2, TResult>? userWithFollowedAtVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UserWithFollowedAtVariant1 is { } __value0 && userWithFollowedAtVariant1 != null)
            {
                return userWithFollowedAtVariant1(__value0);
            }
            else if (UserWithFollowedAtVariant2 is { } __value1 && userWithFollowedAtVariant2 != null)
            {
                return userWithFollowedAtVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::SoundCloud.UserWithFollowedAtVariant1>? userWithFollowedAtVariant1 = null,

            global::System.Action<global::SoundCloud.UserWithFollowedAtVariant2>? userWithFollowedAtVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UserWithFollowedAtVariant1 is { } __value0)
            {
                userWithFollowedAtVariant1?.Invoke(__value0);
            }
            else if (UserWithFollowedAtVariant2 is { } __value1)
            {
                userWithFollowedAtVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::SoundCloud.UserWithFollowedAtVariant1>? userWithFollowedAtVariant1 = null,
            global::System.Action<global::SoundCloud.UserWithFollowedAtVariant2>? userWithFollowedAtVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (UserWithFollowedAtVariant1 is { } __value0)
            {
                userWithFollowedAtVariant1?.Invoke(__value0);
            }
            else if (UserWithFollowedAtVariant2 is { } __value1)
            {
                userWithFollowedAtVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                UserWithFollowedAtVariant1,
                typeof(global::SoundCloud.UserWithFollowedAtVariant1),
                UserWithFollowedAtVariant2,
                typeof(global::SoundCloud.UserWithFollowedAtVariant2),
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
        public bool Equals(UserWithFollowedAt other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::SoundCloud.UserWithFollowedAtVariant1?>.Default.Equals(UserWithFollowedAtVariant1, other.UserWithFollowedAtVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::SoundCloud.UserWithFollowedAtVariant2?>.Default.Equals(UserWithFollowedAtVariant2, other.UserWithFollowedAtVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(UserWithFollowedAt obj1, UserWithFollowedAt obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<UserWithFollowedAt>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(UserWithFollowedAt obj1, UserWithFollowedAt obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is UserWithFollowedAt o && Equals(o);
        }
    }
}
