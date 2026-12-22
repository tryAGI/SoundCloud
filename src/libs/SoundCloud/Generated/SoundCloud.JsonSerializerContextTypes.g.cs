
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace SoundCloud
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.OAuthToken? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.OAuthTokenGrantType? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackMetadataRequest? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackMetadataRequestTrack? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackMetadataRequestTrackSharing? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackMetadataRequestTrackEmbeddableBy? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackMetadataRequestTrackLicense? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Storefront? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.StorefrontType? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.StorefrontUpdateRequest? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.StorefrontUpdateRequestType? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.CreateUpdatePlaylistRequest? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.CreateUpdatePlaylistRequestPlaylist? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.CreateUpdatePlaylistRequestPlaylistSharing? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.CreateUpdatePlaylistRequestPlaylistTrack>? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.CreateUpdatePlaylistRequestPlaylistTrack? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.CreateUpdatePlaylistRequestPlaylistSetType? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.CreateUpdatePlaylistFormRequest? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.CreateUpdatePlaylistFormRequestPlaylistSharing? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.CreateUpdatePlaylistFormRequestPlaylistSetType? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackDataRequest? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackDataRequestTrackSharing? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackDataRequestTrackEmbeddableBy? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackDataRequestTrackLicense? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackUpdateFormRequest? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackUpdateFormRequestTrackSharing? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackUpdateFormRequestTrackEmbeddableBy? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackUpdateFormRequestTrackLicense? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Found? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Error? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.ErrorError>? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.ErrorError? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TooManyRequests? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TooManyRequestsVariant2? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackCreationLimited? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackCreationLimitedVariant2? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackCreationLimitedVariant2ErrorCode? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.User? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<byte[]>? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.UserSubscription? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.UserSubscriptionProduct? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Me? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.MeQuota? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.MeSubscription? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.MeSubscriptionProduct? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.MeUploadEligibility? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Users? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.User?>? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Track? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.AllOf<global::SoundCloud.User, object>? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackAccess? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackWithLikedAt? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackWithLikedAtVariant1? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackWithLikedAtVariant1Access? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.TrackWithLikedAtVariant2? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.LikesTracks? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.AllOf<global::SoundCloud.LikesTracksCollectionItemVariant1, global::SoundCloud.LikesTracksCollectionItemVariant2>>? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.AllOf<global::SoundCloud.LikesTracksCollectionItemVariant1, global::SoundCloud.LikesTracksCollectionItemVariant2>? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.LikesTracksCollectionItemVariant1? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.LikesTracksCollectionItemVariant1Access? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.LikesTracksCollectionItemVariant2? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.UserWithFollowedAt? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.UserWithFollowedAtVariant1? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.UserWithFollowedAtVariant1Subscription? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.UserWithFollowedAtVariant1SubscriptionProduct? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.UserWithFollowedAtVariant2? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Followers? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.AllOf<global::SoundCloud.FollowersCollectionItemVariant1, global::SoundCloud.FollowersCollectionItemVariant2>>? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.AllOf<global::SoundCloud.FollowersCollectionItemVariant1, global::SoundCloud.FollowersCollectionItemVariant2>? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.FollowersCollectionItemVariant1? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.FollowersCollectionItemVariant1Subscription? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.FollowersCollectionItemVariant1SubscriptionProduct? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.FollowersCollectionItemVariant2? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Tracks? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.Track>? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Playlist? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.AllOf<object, global::SoundCloud.User>? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.PlaylistWithLikedAt? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.PlaylistWithLikedAtVariant1? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.PlaylistWithLikedAtVariant2? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.LikesPlaylists? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.AllOf<global::SoundCloud.LikesPlaylistsCollectionItemVariant1, global::SoundCloud.LikesPlaylistsCollectionItemVariant2>>? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.AllOf<global::SoundCloud.LikesPlaylistsCollectionItemVariant1, global::SoundCloud.LikesPlaylistsCollectionItemVariant2>? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.LikesPlaylistsCollectionItemVariant1? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.LikesPlaylistsCollectionItemVariant2? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.SystemPlaylist? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.SystemPlaylistWithLikedAt? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.SystemPlaylistWithLikedAtVariant1? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.SystemPlaylistWithLikedAtVariant2? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.LikesSystemPlaylists? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.AllOf<global::SoundCloud.LikesSystemPlaylistsCollectionItemVariant1, global::SoundCloud.LikesSystemPlaylistsCollectionItemVariant2>>? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.AllOf<global::SoundCloud.LikesSystemPlaylistsCollectionItemVariant1, global::SoundCloud.LikesSystemPlaylistsCollectionItemVariant2>? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.LikesSystemPlaylistsCollectionItemVariant1? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.LikesSystemPlaylistsCollectionItemVariant2? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.SystemPlaylists? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.SystemPlaylist>? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Playlists? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.Playlist>? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Activities? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.ActivitiesCollectionItem>? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.ActivitiesCollectionItem? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.AnyOf<global::SoundCloud.Track, global::SoundCloud.Playlist>? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.WebProfile>? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.WebProfile? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Comment? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.CommentUser? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Comments? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.Comment>? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Streams? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.AllOf<global::SoundCloud.TrackDataRequest, object>? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.AllOf<global::SoundCloud.CreateUpdatePlaylistFormRequest, object>? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.CreateTracksCommentsRequest? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.CreateTracksCommentsRequestComment? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.OneOf<string, double?>? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeActivitiesAcces>? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeActivitiesAcces? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeActivitiesAllOwnAcces>? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeActivitiesAllOwnAcces? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeActivitiesTracksAcces>? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeActivitiesTracksAcces? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeFeedAcces>? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeFeedAcces? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeFeedTracksAcces>? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeFeedTracksAcces? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeRecentlyPlayedTracksAcces>? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeRecentlyPlayedTracksAcces? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeLikesTracksAcces>? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeLikesTracksAcces? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeFollowingsTracksAcces>? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeFollowingsTracksAcces? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeTracksSort? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeRepostsTracksAcces>? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeRepostsTracksAcces? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetTracksBpm? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetTracksDuration? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetTracksCreatedAt? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetTracksAcces>? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetTracksAcces? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetPlaylistsAcces>? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetPlaylistsAcces? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetPlaylistsTracksAcces>? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetPlaylistsTracksAcces? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetTracksRelatedAcces>? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetTracksRelatedAcces? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetSystemPlaylistsAcces>? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetSystemPlaylistsAcces? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetUsersPlaylistsAcces>? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetUsersPlaylistsAcces? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetUsersTracksAcces>? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetUsersTracksAcces? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetUsersTracksSort? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetUsersLikesTracksAcces>? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetUsersLikesTracksAcces? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetUsersRepostsTracksAcces>? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetUsersRepostsTracksAcces? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.OneOf<global::SoundCloud.Tracks, global::System.Collections.Generic.IList<global::SoundCloud.Track>>? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.OneOf<global::SoundCloud.Playlists, global::System.Collections.Generic.IList<global::SoundCloud.Playlist>>? Type164 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.CreateUpdatePlaylistRequestPlaylistTrack>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.ErrorError>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<byte[]>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.User?>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.AllOf<global::SoundCloud.LikesTracksCollectionItemVariant1, global::SoundCloud.LikesTracksCollectionItemVariant2>>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.AllOf<global::SoundCloud.FollowersCollectionItemVariant1, global::SoundCloud.FollowersCollectionItemVariant2>>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.Track>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.AllOf<global::SoundCloud.LikesPlaylistsCollectionItemVariant1, global::SoundCloud.LikesPlaylistsCollectionItemVariant2>>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.AllOf<global::SoundCloud.LikesSystemPlaylistsCollectionItemVariant1, global::SoundCloud.LikesSystemPlaylistsCollectionItemVariant2>>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.SystemPlaylist>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.Playlist>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.ActivitiesCollectionItem>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.WebProfile>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.Comment>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeActivitiesAcces>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeActivitiesAllOwnAcces>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeActivitiesTracksAcces>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeFeedAcces>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeFeedTracksAcces>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeRecentlyPlayedTracksAcces>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeLikesTracksAcces>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeFollowingsTracksAcces>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeRepostsTracksAcces>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetTracksAcces>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetPlaylistsAcces>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetPlaylistsTracksAcces>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetTracksRelatedAcces>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetSystemPlaylistsAcces>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetUsersPlaylistsAcces>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetUsersTracksAcces>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetUsersLikesTracksAcces>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetUsersRepostsTracksAcces>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.OneOf<global::SoundCloud.Tracks, global::System.Collections.Generic.List<global::SoundCloud.Track>>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.OneOf<global::SoundCloud.Playlists, global::System.Collections.Generic.List<global::SoundCloud.Playlist>>? ListType33 { get; set; }
    }
}