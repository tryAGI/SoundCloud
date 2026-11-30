
#nullable enable

namespace SoundCloud
{
    /// <summary>
    /// Whether the user can upload right now, with their remaining uploads and upload duration. `null` when eligibility could not be determined, which is different from `upload_allowed: false`.
    /// </summary>
    public sealed partial class MeUploadEligibility
    {
        /// <summary>
        /// whether the user can upload right now.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("upload_allowed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool UploadAllowed { get; set; }

        /// <summary>
        /// earliest time uploading may become allowed again, in the format `yyyy/MM/dd HH:mm:ss +0000`. `null` when uploading is allowed or no resume time is known.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resume_at")]
        public string? ResumeAt { get; set; }

        /// <summary>
        /// remaining uploads under the user's upload limits. `0` when at or over a limit; `null` when unlimited.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("remaining_uploads")]
        public int? RemainingUploads { get; set; }

        /// <summary>
        /// remaining upload duration in seconds. `0` when at or over the limit; `null` when unlimited.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("remaining_duration_seconds")]
        public int? RemainingDurationSeconds { get; set; }

        /// <summary>
        /// Raw JSON properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, global::System.Text.Json.JsonElement> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, global::System.Text.Json.JsonElement>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MeUploadEligibility" /> class.
        /// </summary>
        /// <param name="uploadAllowed">
        /// whether the user can upload right now.
        /// </param>
        /// <param name="resumeAt">
        /// earliest time uploading may become allowed again, in the format `yyyy/MM/dd HH:mm:ss +0000`. `null` when uploading is allowed or no resume time is known.
        /// </param>
        /// <param name="remainingUploads">
        /// remaining uploads under the user's upload limits. `0` when at or over a limit; `null` when unlimited.
        /// </param>
        /// <param name="remainingDurationSeconds">
        /// remaining upload duration in seconds. `0` when at or over the limit; `null` when unlimited.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MeUploadEligibility(
            bool uploadAllowed,
            string? resumeAt,
            int? remainingUploads,
            int? remainingDurationSeconds)
        {
            this.UploadAllowed = uploadAllowed;
            this.ResumeAt = resumeAt;
            this.RemainingUploads = remainingUploads;
            this.RemainingDurationSeconds = remainingDurationSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MeUploadEligibility" /> class.
        /// </summary>
        public MeUploadEligibility()
        {
        }

    }
}