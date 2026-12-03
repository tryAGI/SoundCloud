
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
        public global::SoundCloud.Tracks? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.Track>? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Playlist? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.AllOf<object, global::SoundCloud.User>? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.PlaylistWithLikedAt? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.PlaylistWithLikedAtVariant1? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.PlaylistWithLikedAtVariant2? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.LikesPlaylists? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.AllOf<global::SoundCloud.LikesPlaylistsCollectionItemVariant1, global::SoundCloud.LikesPlaylistsCollectionItemVariant2>>? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.AllOf<global::SoundCloud.LikesPlaylistsCollectionItemVariant1, global::SoundCloud.LikesPlaylistsCollectionItemVariant2>? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.LikesPlaylistsCollectionItemVariant1? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.LikesPlaylistsCollectionItemVariant2? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.SystemPlaylist? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.SystemPlaylistWithLikedAt? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.SystemPlaylistWithLikedAtVariant1? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.SystemPlaylistWithLikedAtVariant2? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.LikesSystemPlaylists? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.AllOf<global::SoundCloud.LikesSystemPlaylistsCollectionItemVariant1, global::SoundCloud.LikesSystemPlaylistsCollectionItemVariant2>>? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.AllOf<global::SoundCloud.LikesSystemPlaylistsCollectionItemVariant1, global::SoundCloud.LikesSystemPlaylistsCollectionItemVariant2>? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.LikesSystemPlaylistsCollectionItemVariant1? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.LikesSystemPlaylistsCollectionItemVariant2? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.SystemPlaylists? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.SystemPlaylist>? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Playlists? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.Playlist>? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Activities? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.ActivitiesCollectionItem>? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.ActivitiesCollectionItem? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.AnyOf<global::SoundCloud.Track, global::SoundCloud.Playlist>? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.WebProfile>? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.WebProfile? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Comment? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.CommentUser? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Comments? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.Comment>? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.Streams? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.AllOf<global::SoundCloud.TrackDataRequest, object>? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.AllOf<global::SoundCloud.CreateUpdatePlaylistFormRequest, object>? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.CreateTracksCommentsRequest? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.CreateTracksCommentsRequestComment? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.OneOf<string, double?>? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeActivitiesAcces>? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeActivitiesAcces? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeActivitiesAllOwnAcces>? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeActivitiesAllOwnAcces? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeActivitiesTracksAcces>? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeActivitiesTracksAcces? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeFeedAcces>? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeFeedAcces? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeFeedTracksAcces>? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeFeedTracksAcces? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeRecentlyPlayedTracksAcces>? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeRecentlyPlayedTracksAcces? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeLikesTracksAcces>? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeLikesTracksAcces? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeFollowingsTracksAcces>? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeFollowingsTracksAcces? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeTracksSort? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetMeRepostsTracksAcces>? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetMeRepostsTracksAcces? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetTracksBpm? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetTracksDuration? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetTracksCreatedAt? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetTracksAcces>? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetTracksAcces? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetPlaylistsAcces>? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetPlaylistsAcces? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetPlaylistsTracksAcces>? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetPlaylistsTracksAcces? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetTracksRelatedAcces>? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetTracksRelatedAcces? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetSystemPlaylistsAcces>? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetSystemPlaylistsAcces? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetUsersPlaylistsAcces>? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetUsersPlaylistsAcces? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetUsersTracksAcces>? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetUsersTracksAcces? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetUsersTracksSort? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetUsersLikesTracksAcces>? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetUsersLikesTracksAcces? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::SoundCloud.GetUsersRepostsTracksAcces>? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.GetUsersRepostsTracksAcces? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.OneOf<global::SoundCloud.Tracks, global::System.Collections.Generic.IList<global::SoundCloud.Track>>? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.OneOf<global::SoundCloud.Playlists, global::System.Collections.Generic.IList<global::SoundCloud.Playlist>>? Type152 { get; set; }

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
        public global::System.Collections.Generic.List<global::SoundCloud.Track>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.AllOf<global::SoundCloud.LikesPlaylistsCollectionItemVariant1, global::SoundCloud.LikesPlaylistsCollectionItemVariant2>>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.AllOf<global::SoundCloud.LikesSystemPlaylistsCollectionItemVariant1, global::SoundCloud.LikesSystemPlaylistsCollectionItemVariant2>>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.SystemPlaylist>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.Playlist>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.ActivitiesCollectionItem>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.WebProfile>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.Comment>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeActivitiesAcces>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeActivitiesAllOwnAcces>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeActivitiesTracksAcces>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeFeedAcces>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeFeedTracksAcces>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeRecentlyPlayedTracksAcces>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeLikesTracksAcces>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeFollowingsTracksAcces>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetMeRepostsTracksAcces>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetTracksAcces>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetPlaylistsAcces>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetPlaylistsTracksAcces>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetTracksRelatedAcces>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetSystemPlaylistsAcces>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetUsersPlaylistsAcces>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetUsersTracksAcces>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetUsersLikesTracksAcces>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::SoundCloud.GetUsersRepostsTracksAcces>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.OneOf<global::SoundCloud.Tracks, global::System.Collections.Generic.List<global::SoundCloud.Track>>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::SoundCloud.OneOf<global::SoundCloud.Playlists, global::System.Collections.Generic.List<global::SoundCloud.Playlist>>? ListType32 { get; set; }
    }
}