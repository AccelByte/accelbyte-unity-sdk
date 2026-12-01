// Copyright (c) 2024 - 2025 AccelByte Inc. All Rights Reserved.
// This is licensed software from AccelByte Inc, for limitations
// and restrictions contact your company contract manager.

using AccelByte.Core;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json;
using System.Runtime.Serialization;
using UnityEngine.Scripting;
using System.ComponentModel;
using System;
using System.Collections.Generic;

namespace AccelByte.Models
{
    [JsonConverter(typeof(StringEnumConverter)), System.Serializable]
    public enum ChallengeSortBy
    {
        [Description("updatedAt:asc"), EnumMember(Value = "updatedAt:asc")]
        UpdatedAtAsc,
        [Description("updatedAt:desc"), EnumMember(Value = "updatedAt:desc")]
        UpdatedAtDesc,
        [Description("createdAt:asc"), EnumMember(Value = "createdAt:asc")]
        CreatedAtAsc,
        [Description("createdAt:desc"), EnumMember(Value = "createdAt:desc")]
        CreatedAtDesc,
    }

    [JsonConverter(typeof(StringEnumConverter)), System.Serializable]
    public enum ChallengeStatus
    {
        None,
        [Description("INIT"), EnumMember(Value = "INIT")]
        Init,
        [Description("RETIRED"), EnumMember(Value = "RETIRED")]
        Retired,
        [Description("TIED"), EnumMember(Value = "TIED")]
        Tied
    }

    [JsonConverter(typeof(ChallengeStringEnumConverter)), System.Serializable]
    public enum ChallengeRewardStatus
    {
        None,
        [Description("CLAIMED"), EnumMember(Value = "CLAIMED")]
        Claimed,
        [Description("UNCLAIMED"), EnumMember(Value = "UNCLAIMED")]
        Unclaimed,
        /// <summary>
        /// The grant failed and the reward is still owed.
        /// </summary>
        [Description("GRANT_FAILED"), EnumMember(Value = "GRANT_FAILED")]
        GrantFailed,
        /// <summary>
        /// An admin resolved the failed grant without granting it; the reward is no longer owed.
        /// </summary>
        [Description("VOIDED"), EnumMember(Value = "VOIDED")]
        Voided
    }

    /// <summary>
    /// When a player's first cycle starts.
    /// </summary>
    [JsonConverter(typeof(ChallengeStringEnumConverter)), System.Serializable]
    public enum ChallengeStartMode
    {
        None,
        /// <summary>
        /// Every player follows the challenge calendar.
        /// </summary>
        [Description("calendar"), EnumMember(Value = "calendar")]
        Calendar,
        /// <summary>
        /// Each player starts at Day 1 when they first open the challenge.
        /// </summary>
        [Description("player"), EnumMember(Value = "player")]
        Player
    }

    /// <summary>
    /// How the cycles of a challenge make up its track.
    /// </summary>
    [JsonConverter(typeof(ChallengeStringEnumConverter)), System.Serializable]
    public enum ChallengeModel
    {
        None,
        [Description("fixedCalendar"), EnumMember(Value = "fixedCalendar")]
        FixedCalendar,
        [Description("cumulative"), EnumMember(Value = "cumulative")]
        Cumulative,
        [Description("streak"), EnumMember(Value = "streak")]
        Streak
    }

    /// <summary>
    /// What happens when a player reaches the end of the track.
    /// </summary>
    [JsonConverter(typeof(ChallengeStringEnumConverter)), System.Serializable]
    public enum ChallengeOnTrackEnd
    {
        None,
        [Description("stop"), EnumMember(Value = "stop")]
        Stop,
        [Description("restart"), EnumMember(Value = "restart")]
        Restart
    }

    /// <summary>
    /// How long a broken streak is held for recovery.
    /// </summary>
    [JsonConverter(typeof(ChallengeStringEnumConverter)), System.Serializable]
    public enum ChallengeHoldWindow
    {
        None,
        [Description("endOfDay"), EnumMember(Value = "endOfDay")]
        EndOfDay,
        [Description("endOfCycle"), EnumMember(Value = "endOfCycle")]
        EndOfCycle
    }

    [JsonConverter(typeof(ChallengeStringEnumConverter)), System.Serializable]
    public enum ChallengeCycleState
    {
        None,
        [Description("UPCOMING"), EnumMember(Value = "UPCOMING")]
        Upcoming,
        [Description("IN_PROGRESS"), EnumMember(Value = "IN_PROGRESS")]
        InProgress,
        [Description("READY_TO_CLAIM"), EnumMember(Value = "READY_TO_CLAIM")]
        ReadyToClaim,
        [Description("CLAIMED"), EnumMember(Value = "CLAIMED")]
        Claimed,
        [Description("MISSED"), EnumMember(Value = "MISSED")]
        Missed,
        [Description("RECOVERING"), EnumMember(Value = "RECOVERING")]
        Recovering,
        [Description("EXPIRED"), EnumMember(Value = "EXPIRED")]
        Expired
    }

    /// <summary>
    /// Reads a challenge enum from its string value. A value this SDK version does not know is read as None
    /// (or null for a nullable field) so that a new backend value does not fail the whole response.
    /// </summary>
    [Preserve]
    internal class ChallengeStringEnumConverter : StringEnumConverter
    {
        [Preserve]
        public ChallengeStringEnumConverter()
        {
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            try
            {
                return base.ReadJson(reader, objectType, existingValue, serializer);
            }
            catch (JsonSerializationException)
            {
                return Nullable.GetUnderlyingType(objectType) != null ? null : Activator.CreateInstance(objectType);
            }
        }
    }

    [DataContract, Preserve]
    public class ChallengeMeta
    {
        [DataMember(Name = "description")] public string Description;
        [DataMember(Name = "endDate")] public string EndDate;
        [DataMember(Name = "name")] public string Name;
        [DataMember(Name = "startDate")] public string StartDate;
    }

    [DataContract, Preserve]
    public class ChallengePeriodMeta
    {
        [DataMember(Name = "endTime")] public string EndTime;
        [DataMember(Name = "startTime")] public string StartTime;
    }

    [DataContract, Preserve]
    public class ChallengeMetaResponse : ChallengeMeta
    {
        [DataMember(Name = "code")] public string Code;
        [DataMember(Name = "userId")] public string UserId;
        [DataMember(Name = "period")] public ChallengePeriodMeta Period;
    }

    [DataContract, Preserve]
    public class ChallengeBase : ChallengeMeta
    {
        [DataMember(Name = "activeGoalsPerRotation")] public int ActiveGoalsPerRotation;
        [DataMember(Name = "assignmentRule")] public string AssignmentRule;
        [DataMember(Name = "endAfter")] public int EndAfter;
        [DataMember(Name = "goalsVisibility")] public string GoalsVisibility;
        [DataMember(Name = "rotation")] public string Rotation;
        [DataMember(Name = "resetConfig")] public ChallengeResetConfig ResetConfig;
        [DataMember(Name = "repeatAfter")] public int RepeatAfter;
        [DataMember(Name = "randomizedPerRotation")] public bool RandomizedPerRotation;
        [DataMember(Name = "tags")] public string[] Tags;
        /// <summary>
        /// When a player's first cycle starts. Null when the challenge does not set it, and left out of a request when null.
        /// </summary>
        [DataMember(Name = "startMode", EmitDefaultValue = false)] public ChallengeStartMode? StartMode;
        /// <summary>
        /// Fixed calendar, cumulative or streak. Null when the challenge does not set it, and left out of a request when null.
        /// </summary>
        [DataMember(Name = "model", EmitDefaultValue = false)] public ChallengeModel? Model;
        /// <summary>
        /// Stop or restart at the end of the track. Null when the challenge does not set it, and left out of a request when null.
        /// </summary>
        [DataMember(Name = "onTrackEnd", EmitDefaultValue = false)] public ChallengeOnTrackEnd? OnTrackEnd;
        /// <summary>
        /// How long a broken streak is held. Null when the challenge does not set it, and left out of a request when null.
        /// </summary>
        [DataMember(Name = "holdWindow", EmitDefaultValue = false)] public ChallengeHoldWindow? HoldWindow;
        /// <summary>
        /// Missed-cycle recovery config. Null when the challenge has none, and left out of a request when null.
        /// </summary>
        [DataMember(Name = "recovery", EmitDefaultValue = false)] public ChallengeRecoveryConfig Recovery;
        /// <summary>
        /// Whether completed goals grant their rewards without a claim call. Left out of a request when null.
        /// </summary>
        [DataMember(Name = "autoClaim", EmitDefaultValue = false)] public bool? AutoClaim;
    }

    [DataContract, Preserve]
    public class ChallengeResponseInfo : ChallengeBase
    {
        [DataMember(Name = "code")] public string Code;
        [DataMember(Name = "status")] public string Status;
        [DataMember(Name = "updatedAt")] public string UpdatedAt;
        [DataMember(Name = "createdAt")] public string CreatedAt;
        /// <summary>
        /// When auto-claim was turned on (RFC 3339), empty when it is off.
        /// </summary>
        [DataMember(Name = "autoClaimEnabledAt")] public string AutoClaimEnabledAt;
    }

    [DataContract, Preserve]
    public class ChallengeRecoveryCycleCost
    {
        [DataMember(Name = "cycle")] public int Cycle;
        [DataMember(Name = "cost")] public long Cost;
    }

    /// <summary>
    /// Missed-cycle recovery config of a challenge. A limit the backend leaves out is null; a null limit is left out of a request.
    /// </summary>
    [DataContract, Preserve]
    public class ChallengeRecoveryConfig
    {
        [DataMember(Name = "enabled")] public bool Enabled;
        [DataMember(Name = "currencyCode", EmitDefaultValue = false)] public string CurrencyCode;
        /// <summary>
        /// Cost of a recovery in CurrencyCode. 0 means free, and is sent.
        /// </summary>
        [DataMember(Name = "defaultCost", EmitDefaultValue = false)] public long? DefaultCost;
        /// <summary>
        /// Per-cycle costs that override DefaultCost.
        /// </summary>
        [DataMember(Name = "cycleCosts", EmitDefaultValue = false)] public ChallengeRecoveryCycleCost[] CycleCosts;
        /// <summary>
        /// How many past cycles can be recovered.
        /// </summary>
        [DataMember(Name = "lookBack", EmitDefaultValue = false)] public int? LookBack;
        [DataMember(Name = "freePerMonth", EmitDefaultValue = false)] public int? FreePerMonth;
        [DataMember(Name = "paidPerMonth", EmitDefaultValue = false)] public int? PaidPerMonth;
        [DataMember(Name = "maxPerDay", EmitDefaultValue = false)] public int? MaxPerDay;
    }
    
    [DataContract, Preserve]
    public class RandomizedChallengeResponse
    {
        [DataMember(Name = "namespace")] public string Namespace;
        [DataMember(Name = "challengeCode")] public string ChallengeCode;
        [DataMember(Name = "startTime")] public string StartTime;
        [DataMember(Name = "endTime")] public string EndTime;        
        [DataMember(Name = "updatedAt")] public string UpdatedAt;
        [DataMember(Name = "createdAt")] public string CreatedAt;
        [DataMember(Name = "goals")] public GoalResponseInfo[] Goals;
    }

    [DataContract, Preserve]
    public class ChallengeResetConfig
    {
        [DataMember(Name = "resetDate")] public int ResetDate;
        [DataMember(Name = "resetDay")] public int ResetDay;
        [DataMember(Name = "resetTime")] public string ResetTime;
    }

    [DataContract, Preserve]
    public class CreateChallengeRequest : ChallengeBase
    {
        [DataMember(Name = "code")] public string Code;
    }

    [DataContract, Preserve]
    public class UpdateChallengeRequest : ChallengeBase
    {
    }

    [DataContract, Preserve]
    public class GetChallengesOptionalParamenters : OptionalParametersBase
    {
        /// <summary>
        /// Filter challenges by code
        /// </summary>
        public string Keyword;
        /// <summary>
        /// Filter challenges by tags.
        /// </summary>
        public string[] Tags;
        /// <summary>
        /// Maximum number of items to retrieve.
        /// </summary>
        public int? Limit;
        /// <summary>
        /// Number of item to skip.
        /// </summary>
        public int? Offset;
        /// <summary>
        /// Sort list by attributes.
        /// </summary>
        public ChallengeSortBy? SortBy;
        /// <summary>
        /// Challenge status
        /// </summary>
        public ChallengeStatus? Status;
    }

    [DataContract, Preserve]
    public class ChallengeResponse
    {
        [DataMember(Name = "data")] public ChallengeResponseInfo[] Data;
        [DataMember(Name = "paging")] public Paging Paging;
    }

    [DataContract, Preserve]
    public class GoalResponseBase
    {
        [DataMember(Name = "challengeCode")] public string ChallengeCode;
    }

    [DataContract, Preserve]
    public class GoalResponseInfo : GoalResponseBase
    {
        [DataMember(Name = "code")] public string Code;
        [DataMember(Name = "createdAt")] public string CreatedAt;
        [DataMember(Name = "description")] public string Description;
        [DataMember(Name = "isActive")] public bool IsActive;
        [DataMember(Name = "name")] public string Name;
        [DataMember(Name = "namespace")] public string Namespace;
        [DataMember(Name = "requirementGroups")] public ChallengeRequirement[] RequirementGroups;
        [DataMember(Name = "rewards")] public ChallengeReward[] Rewards;
        [DataMember(Name = "tags")] public string[] Tags;
        [DataMember(Name = "updatedAt")] public string UpdatedAt;
    }

    [DataContract, Preserve]
    public class ChallengeGoalMeta
    {
        [DataMember(Name = "code")] public string Code;
        [DataMember(Name = "description")] public string Description;
        [DataMember(Name = "name")] public string Name;
        [DataMember(Name = "requirementGroups")] public ChallengeRequirement[] RequirementGroups;
        [DataMember(Name = "rewards")] public ChallengeReward[] Rewards;
        [DataMember(Name = "tags")] public string[] Tags;
    }

    [DataContract, Preserve]
    public class GoalProgressionInfo : GoalResponseBase
    {
        [DataMember(Name = "goal")] public ChallengeGoalMeta Goal;
        [DataMember(Name = "goalCode")] public string GoalCode;
        [DataMember(Name = "goalProgressionId")] public string GoalProgressionId;
        [DataMember(Name = "requirementProgressions")] public ChallengeRequirementProgressionResponse[] RequirementProgressions;
        [DataMember(Name = "status")] public string Status;
        [DataMember(Name = "toClaimRewards")] public ChallengeClaimableUserReward[] ToClaimRewards;
    }

    [DataContract, Preserve]
    public class GoalResponse
    {
        [DataMember(Name = "data")] public GoalResponseInfo[] Data;
        [DataMember(Name = "meta")] public ChallengeResponseInfo Meta;
        [DataMember(Name = "paging")] public Paging Paging;
    }

    [DataContract, Preserve]
    public class ChallengeGoalRequestBase
    {
        [DataMember(Name = "description")] public string Description;
        [DataMember(Name = "isActive")] public bool IsActive;
        [DataMember(Name = "name")] public string Name;
        [DataMember(Name = "requirementGroups")] public ChallengeRequirement[] RequirementGroups;
        [DataMember(Name = "rewards")] public ChallengeReward[] Rewards;
        [DataMember(Name = "schedule")] public ChallengeGoalSchedule Schedule;
        [DataMember(Name = "tags")] public string[] Tags;
    }

    [DataContract, Preserve]
    public class CreateChallengeGoalRequest : ChallengeGoalRequestBase
    {
        [DataMember(Name = "code")]public string Code;
    }
    [DataContract, Preserve]
    public class UpdateChallengeGoalRequest : ChallengeGoalRequestBase
    {
    }

    [DataContract, Preserve]
    public class ChallengePeriod
    {
        [DataMember(Name = "startTime")] public string StartTime;
        [DataMember(Name = "endTime")] public string EndTime;
        [DataMember(Name = "slot")] public int Slot;
    }

    [DataContract, Preserve]
    public class ChallengePeriodResponse
    {
        [DataMember(Name = "data")] public ChallengePeriod[] Data;
        [DataMember(Name = "paging")] public Paging Paging;
    }

    [DataContract, Preserve]
    public class ChallengeGoalSchedule
    {
        [DataMember(Name = "endTime")] public string EndTime;
        [DataMember(Name = "order")] public int Order;
        [DataMember(Name = "startTime")] public string StartTime;
    }

    [DataContract, Preserve]
    public class ChallengeReward
    {
        [DataMember(Name = "itemId")] public string ItemId;
        [DataMember(Name = "itemName")] public string ItemName;
        [DataMember(Name = "qty")] public float Quantity;
        [DataMember(Name = "type")] public string Type;
    }

    [DataContract, Preserve]
    public class ChallengeClaimableUserReward : ChallengeReward
    {
        [DataMember(Name = "goalProgressionId")] public string GoalProgressionId;
        [DataMember(Name = "id")] public string Id;
        [DataMember(Name = "status")] public ChallengeRewardStatus Status;
    }

    [DataContract, Preserve]
    public class GoalProgressionResponse
    {
        [DataMember(Name = "data")] public GoalProgressionInfo[] Data;
        [DataMember(Name = "meta")] public ChallengeMetaResponse Meta;
        [DataMember(Name = "paging")] internal GoalProgressionPaging Paging;
        /// <summary>
        /// The player's cycles. Fixed calendar challenges with recovery only, otherwise null.
        /// </summary>
        [DataMember(Name = "cycles")] public ChallengeCycleStateInfo[] Cycles;
        /// <summary>
        /// What the player can still recover. Null when the challenge has no recovery.
        /// </summary>
        [DataMember(Name = "recovery")] public ChallengeRecoveryStatus Recovery;
        /// <summary>
        /// The player's track. Streak and cumulative challenges only, otherwise null.
        /// </summary>
        [DataMember(Name = "track")] public ChallengeTrack Track;
    }

    [DataContract, Preserve]
    public class ChallengeCycleStateInfo
    {
        [DataMember(Name = "cycle")] public int Cycle;
        /// <summary>
        /// Start of the cycle, the value to pass to RecoverCycle. Null when the backend sends an empty time.
        /// </summary>
        [DataMember(Name = "cycleStart")] public DateTime? CycleStart;
        [DataMember(Name = "state")] public ChallengeCycleState State;
        /// <summary>
        /// Cost to recover the cycle; null when the cycle cannot be recovered.
        /// </summary>
        [DataMember(Name = "cost")] public long? Cost;
    }

    /// <summary>
    /// The player's remaining recoveries. A limit the challenge does not set is null.
    /// </summary>
    [DataContract, Preserve]
    public class ChallengeRecoveryStatus
    {
        [DataMember(Name = "enabled")] public bool Enabled;
        [DataMember(Name = "currencyCode")] public string CurrencyCode;
        [DataMember(Name = "freeRemaining")] public int? FreeRemaining;
        [DataMember(Name = "paidRemaining")] public int? PaidRemaining;
        [DataMember(Name = "perDayRemaining")] public int? PerDayRemaining;
    }

    /// <summary>
    /// A range of steps that share a state, From and To inclusive.
    /// </summary>
    [DataContract, Preserve]
    public class ChallengeTrackStateRange
    {
        [DataMember(Name = "from")] public int From;
        [DataMember(Name = "to")] public int To;
        [DataMember(Name = "state")] public ChallengeCycleState State;
    }

    [DataContract, Preserve]
    public class ChallengeRecoverableCycle
    {
        /// <summary>
        /// Start of the cycle, the value to pass to RecoverCycle. Null when the backend sends an empty time.
        /// </summary>
        [DataMember(Name = "cycleStart")] public DateTime? CycleStart;
        [DataMember(Name = "cost")] public long Cost;
        [DataMember(Name = "state")] public ChallengeCycleState State;
    }

    /// <summary>
    /// A broken streak that is held: recover its cycles before HoldUntil, or start over with RestartStreak.
    /// </summary>
    [DataContract, Preserve]
    public class ChallengePendingBreak
    {
        /// <summary>
        /// End of the hold (UTC). Null when the backend sends an empty time.
        /// </summary>
        [DataMember(Name = "holdUntil")] public DateTime? HoldUntil;
        [DataMember(Name = "recoverableCycles")] public ChallengeRecoverableCycle[] RecoverableCycles;
    }

    [DataContract, Preserve]
    public class ChallengePreviousRun
    {
        [DataMember(Name = "run")] public int Run;
        [DataMember(Name = "states")] public ChallengeTrackStateRange[] States;
    }

    [DataContract, Preserve]
    public class ChallengeTrack
    {
        [DataMember(Name = "model")] public ChallengeModel Model;
        [DataMember(Name = "run")] public int Run;
        [DataMember(Name = "step")] public int Step;
        [DataMember(Name = "totalSteps")] public int TotalSteps;
        [DataMember(Name = "nextStep")] public int NextStep;
        [DataMember(Name = "advancedThisCycle")] public bool AdvancedThisCycle;
        [DataMember(Name = "runComplete")] public bool RunComplete;
        [DataMember(Name = "states")] public ChallengeTrackStateRange[] States;
        [DataMember(Name = "streak")] public int Streak;
        [DataMember(Name = "streakAtRisk")] public bool StreakAtRisk;
        /// <summary>
        /// Null unless the streak is broken and held.
        /// </summary>
        [DataMember(Name = "pendingBreak")] public ChallengePendingBreak PendingBreak;
        /// <summary>
        /// Null until the player has finished or restarted a run.
        /// </summary>
        [DataMember(Name = "previousRun")] public ChallengePreviousRun PreviousRun;
    }
    
    [DataContract, Preserve]
    public class GoalProgressionPaging
    {
        [DataMember(Name = "first")] public string First;
        [DataMember(Name = "last")] public string Last;
        [DataMember(Name = "next")] public string Next;
        [DataMember(Name = "previous")] public string Previous;
    }

    [DataContract, Preserve]
    public class ChallengeRequirementProgressionResponse
    {
        [DataMember(Name = "completedAt")] public string CompletedAt;
        [DataMember(Name = "currentValue")] public double CurrentValue;
        [DataMember(Name = "id")] public string Id;
        [DataMember(Name = "targetValue")] public double TargetValue;
        [DataMember(Name = "matcher")] public string Matcher;
        [DataMember(Name = "parameterName")] public string ParameterName;
        [DataMember(Name = "parameterType")] public string ParameterType;
        [DataMember(Name = "statCycleId")] public string StatCycleId;
    }

    [DataContract, Preserve]
    public class ChallengeRequirement
    {
        [DataMember(Name = "operator")] public string Operator;
        [DataMember(Name = "predicates")] public ChallengePredicate[] Predicates;
    }

    [DataContract, Preserve]
    public class ChallengePredicate
    {
        [DataMember(Name = "matcher")] public string Matcher;
        [DataMember(Name = "parameterName")] public string ParameterName;
        [DataMember(Name = "parameterType")] public string ParameterType;
        [DataMember(Name = "targetValue")] public double TargetValue;
        [DataMember(Name = "statCycleId")] public string StatCycleId;
    }

    [DataContract, Preserve]
    public class UserRewards
    {
        [DataMember(Name = "data")] public UserReward[] Data;
        [DataMember(Name = "paging")] public Paging Paging;
    }

    [DataContract, Preserve]
    public class UserReward
    {
        [DataMember(Name = "challengeCode")] public string ChallengeCode;
        [DataMember(Name = "createdAt")] public string CreatedAt;
        [DataMember(Name = "goalCode")] public string GoalCode;
        [DataMember(Name = "goalProgressionId")] public string GoalProgressionId;
        [DataMember(Name = "id")] public string Id;
        [DataMember(Name = "itemId")] public string ItemId;
        [DataMember(Name = "itemName")] public string ItemName;
        [DataMember(Name = "qty")] public float Quantity;
        [DataMember(Name = "status")] public string Status;
        [DataMember(Name = "type")] public string Type;
        [DataMember(Name = "updatedAt")] public string UpdatedAt;
        [DataMember(Name = "userId")] public string UserId;
    }

    [DataContract, Preserve]
    public class ClaimRewardRequest
    {
        [DataMember(Name = "rewardIDs")] public string[] RewardIDs;
    }

    [DataContract, Preserve]
    public class ChallengeBulkClaimRewardRequest : ClaimRewardRequest
    {
        [DataMember(Name = "userId")] public string UserId;
    }

    [DataContract, Preserve]
    public class ChallengeBulkClaimRewardResponse
    {
        [DataMember(Name = "errorDetail")] public ChallengeBulkClaimError ErrorDetail;
        [DataMember(Name = "isSuccess")] public bool IsSuccess;
        [DataMember(Name = "rewards")] public UserReward[] Rewards;
        [DataMember(Name = "userId")] public string UserId;
    }

    public class ChallengeBulkClaimError
    {
        [DataMember(Name = "attributes")] public Dictionary<string, string> Attributes;
        [DataMember(Name = "errorCode")] public int ErrorCode;
        [DataMember(Name = "errorMessage")] public string ErrorMessage;
        [DataMember(Name = "message")] public string Message;
        [DataMember(Name = "name")] public string Name;
    }

    [DataContract, Preserve]
    public class ChallengeRecoverCycleResponse
    {
        /// <summary>
        /// Rewards of the recovered cycle, granted by the recovery.
        /// </summary>
        [DataMember(Name = "rewards")] public UserReward[] Rewards;
    }

    [DataContract, Preserve]
    public class ChallengeStreakRestartResponse
    {
        [DataMember(Name = "run")] public int Run;
        [DataMember(Name = "step")] public int Step;
        /// <summary>
        /// Cycle of the new run's first step (UTC). Null when the backend sends an empty time.
        /// </summary>
        [DataMember(Name = "lastStepCycle")] public DateTime? LastStepCycle;
    }

    /// <summary>
    /// A reward that was not granted, and why (for example ITEM_NOT_FOUND, INVALID_ITEM, PLATFORM_ERROR,
    /// STATISTIC_ERROR, GRANT_IN_PROGRESS or NOT_REGRANTABLE).
    /// </summary>
    [DataContract, Preserve]
    public class ChallengeFailedReward
    {
        [DataMember(Name = "id")] public string Id;
        [DataMember(Name = "reason")] public string Reason;
    }

    /// <summary>
    /// Body of the HTTP 422 error of a reward claim or regrant in which some rewards were not granted.
    /// The rewards in Failed stay owed as GRANT_FAILED.
    /// </summary>
    [DataContract, Preserve]
    public class ChallengePartialClaimError
    {
        [DataMember(Name = "errorCode")] public int ErrorCode;
        [DataMember(Name = "errorMessage")] public string ErrorMessage;
        [DataMember(Name = "granted")] public UserReward[] Granted;
        [DataMember(Name = "failed")] public ChallengeFailedReward[] Failed;

        /// <summary>
        /// Read the granted and failed rewards from the error of ClaimReward or RegrantUserRewards.
        /// </summary>
        /// <param name="error">Error passed to the callback</param>
        /// <param name="partialClaimError">The granted and failed rewards, or null</param>
        /// <returns>True when the error body lists granted or failed rewards</returns>
        public static bool TryParse(Error error, out ChallengePartialClaimError partialClaimError)
        {
            partialClaimError = null;

            byte[] body = error?.HttpResponse?.BodyBytes;
            if (body == null || body.Length == 0)
            {
                return false;
            }

            try
            {
                var parsed = body.ToObject<ChallengePartialClaimError>();
                if (parsed == null || (parsed.Granted == null && parsed.Failed == null))
                {
                    return false;
                }

                partialClaimError = parsed;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }

    /// <summary>
    /// A reward whose grant failed and is still owed.
    /// </summary>
    [DataContract, Preserve]
    public class ChallengeFailedGrant
    {
        [DataMember(Name = "id")] public string Id;
        [DataMember(Name = "userId")] public string UserId;
        [DataMember(Name = "challengeCode")] public string ChallengeCode;
        [DataMember(Name = "goalCode")] public string GoalCode;
        [DataMember(Name = "status")] public ChallengeRewardStatus Status;
        [DataMember(Name = "type")] public string Type;
        [DataMember(Name = "itemId")] public string ItemId;
        [DataMember(Name = "qty")] public float Quantity;
        [DataMember(Name = "failureReason")] public string FailureReason;
        [DataMember(Name = "lastError")] public string LastError;
        [DataMember(Name = "attempts")] public int Attempts;
        /// <summary>
        /// Next automatic retry (RFC 3339); null for a permanent failure.
        /// </summary>
        [DataMember(Name = "nextRetryAt")] public string NextRetryAt;
        /// <summary>
        /// True for a statistic grant whose outcome is unknown; regrant it with ConfirmAmbiguous.
        /// </summary>
        [DataMember(Name = "ambiguous")] public bool Ambiguous;
    }

    [DataContract, Preserve]
    public class ChallengeFailedGrantsResponse
    {
        [DataMember(Name = "data")] public ChallengeFailedGrant[] Data;
        [DataMember(Name = "paging")] public Paging Paging;
    }

    [DataContract, Preserve]
    public class ChallengeRegrantRewardsRequest
    {
        [DataMember(Name = "rewardIds")] public string[] RewardIds;
        /// <summary>
        /// Set to true to grant a statistic reward whose earlier grant outcome is unknown.
        /// </summary>
        [DataMember(Name = "confirmAmbiguous")] public bool ConfirmAmbiguous;
    }

    [DataContract, Preserve]
    public class ChallengeRegrantRewardsResponse
    {
        [DataMember(Name = "granted")] public UserReward[] Granted;
        [DataMember(Name = "failed")] public ChallengeFailedReward[] Failed;
    }

    [DataContract, Preserve]
    public class ChallengeResolveFailedGrantsRequest
    {
        [DataMember(Name = "rewardIds")] public string[] RewardIds;
        /// <summary>
        /// Why the rewards are resolved without a grant. Required.
        /// </summary>
        [DataMember(Name = "reason")] public string Reason;
    }

    [DataContract, Preserve]
    public class ChallengeResolveFailedGrantsResponse
    {
        /// <summary>
        /// IDs of the rewards that are now VOIDED.
        /// </summary>
        [DataMember(Name = "resolved")] public string[] Resolved;
        /// <summary>
        /// Rewards that were not resolved, with a reason (NOT_FOUND, NOT_GRANT_FAILED, ALREADY_VOIDED or GRANT_IN_PROGRESS).
        /// </summary>
        [DataMember(Name = "notResolved")] public ChallengeFailedReward[] NotResolved;
    }

    [DataContract, Preserve]
    public class ChallengeFixStreakRequest
    {
        /// <summary>
        /// The step to set. Must differ from the current step.
        /// </summary>
        [DataMember(Name = "step")] public int Step;
        /// <summary>
        /// Why the streak is fixed. Required.
        /// </summary>
        [DataMember(Name = "reason")] public string Reason;
        /// <summary>
        /// Set to true to grant the rewards of the steps the fix moves past.
        /// </summary>
        [DataMember(Name = "grantRewards")] public bool GrantRewards;
        /// <summary>
        /// First step whose rewards are granted. Left out when null.
        /// </summary>
        [DataMember(Name = "grantFromStep", EmitDefaultValue = false)] public int? GrantFromStep;
        /// <summary>
        /// Cycle to record as the last step, RFC 3339 UTC such as 2026-11-25T00:10:00Z. Left out when null.
        /// </summary>
        [DataMember(Name = "lastStepCycle", EmitDefaultValue = false)] public string LastStepCycle;
    }

    [DataContract, Preserve]
    public class ChallengeStreakState
    {
        [DataMember(Name = "run")] public int Run;
        [DataMember(Name = "step")] public int Step;
        /// <summary>
        /// Cycle of the last step (RFC 3339), empty before the first step.
        /// </summary>
        [DataMember(Name = "lastStepCycle")] public string LastStepCycle;
    }

    [DataContract, Preserve]
    public class ChallengeFixStreakResponse
    {
        [DataMember(Name = "before")] public ChallengeStreakState Before;
        [DataMember(Name = "after")] public ChallengeStreakState After;
        [DataMember(Name = "grantedRewardIds")] public string[] GrantedRewardIds;
        [DataMember(Name = "notGrantedRewardIds")] public string[] NotGrantedRewardIds;
    }

    [DataContract, Preserve]
    public class ChallengeEvaluatePlayerProgressionRequest
    {
        [DataMember(Name = "userIds")] public string[] UserIds;
    }
    
    [DataContract, Preserve]
    public class ChallengeScheduleByGoalResponse
    {
        [DataMember(Name = "endTime")] public DateTime EndTime;
        [DataMember(Name = "startTime")] public DateTime StartTime;
    }
    
    [DataContract, Preserve]
    public class ChallengeListScheduleByGoalOptionalParameters : OptionalParametersBase
    {
        public int? Limit;
        public int? Offset;
    }
    
    [DataContract, Preserve]
    public class ChallengeListScheduleByGoalResponse
    {
        [DataMember(Name = "data")] public ChallengeScheduleByGoalResponse[] Data;
        [DataMember(Name = "paging")] public Paging Paging;
    }

    [DataContract, Preserve]
    public class ChallengeGoalInSchedulesResponse
    {
        [DataMember(Name = "challengeCode")] public string ChallengeCode;
        [DataMember(Name = "code")] public string Code;
        [DataMember(Name = "createdAt")] public DateTime CreatedAt;
        [DataMember(Name = "description")] public string Description;
        [DataMember(Name = "isActive")] public bool IsActive;
        [DataMember(Name = "name")] public string Name;
        [DataMember(Name = "namespace")] public string Namespace;
        [DataMember(Name = "requirementGroups")] public ChallengeRequirement[] RequirementGroups;
        [DataMember(Name = "rewards")] public ChallengeReward[] Rewards;
        [DataMember(Name = "tags")] public string[] Tags;
        [DataMember(Name = "updatedAt")] public DateTime UpdatedAt;
    }

    [DataContract, Preserve]
    public class ChallengeScheduleResponse
    {
        [DataMember(Name = "endTime")] public DateTime EndTime;
        [DataMember(Name = "goals")] public ChallengeGoalInSchedulesResponse[] Goals;
        [DataMember(Name = "startTime")] public DateTime StartTime;
    }

    [DataContract, Preserve]
    public class ChallengeListSchedulesOptionalParameters : OptionalParametersBase
    {
        public DateTime? DateTime;
        public int? Limit;
        public int? Offset;
    }
    
    [DataContract, Preserve]
    public class ChallengeListSchedulesResponse
    {
        [DataMember(Name = "data")] public ChallengeScheduleResponse[] Data;
        [DataMember(Name = "paging")] public Paging Paging;
    }

    [Preserve]
    public class GetScheduledChallengeGoalsOptionalParameters : OptionalParametersBase
    {
        /// <summary>
        /// Filter returned scheduled challenge goals based on their tags.
        /// </summary>
        public string[] Tags = null;

        /// <summary>
        /// Amount of entries to offset / traverse on the pagination system.
        /// </summary>
        public int? Offset = 0;

        /// <summary>
        /// Amount of entries to display per page on the pagination system.
        /// </summary>
        public int? Limit = 20;
    }

    [Preserve]
    public class GetChallengeProgressOptionalParameters : OptionalParametersBase
    {
        /// <summary>
        /// Amount of entries to offset / traverse on the pagination system.
        /// </summary>
        public int? Offset = 0;

        /// <summary>
        /// Amount of entries to display per page on the pagination system.
        /// </summary>
        public int? Limit = 20;
    }

    [Preserve]
    public class GetRewardsOptionalParameters : OptionalParametersBase
    {
        /// <summary>
        /// Sort returned entries by provided method.
        /// </summary>
        public ChallengeSortBy? SortBy = ChallengeSortBy.UpdatedAtDesc;

        /// <summary>
        /// Amount of entries to offset / traverse on the pagination system.
        /// </summary>
        public int? Offset = 0;

        /// <summary>
        /// Amount of entries to display per page on the pagination system.
        /// </summary>
        public int? Limit = 20;
    }

    [Preserve]
    public class ClaimRewardOptionalParameters : OptionalParametersBase
    {

    }

    [Preserve]
    public class GetChallengeProgressWithRotationIndexOptionalParameters : OptionalParametersBase
    {
        /// <summary>
        /// Filter results returned via their goal code.
        /// </summary>
        public string GoalCode = string.Empty;

        /// <summary>
        /// Amount of entries to offset / traverse on the pagination system.
        /// </summary>
        public int? Offset = 0;

        /// <summary>
        /// Amount of entries to display per page on the pagination system.
        /// </summary>
        public int? Limit = 20;
    }

    [Preserve]
    public class EvaluateChallengeProgressOptionalParameters : OptionalParametersBase
    {
        /// <summary>
        /// Fill with desired challenge code to evaluate
        /// </summary>
        public string[] ChallengeCodesToEvaluate;
    }

    [Preserve]
    public class BulkClaimRewardOptionalParameters : OptionalParametersBase
    {

    }

    [Preserve]
    public class CreateChallengeOptionalParameters : OptionalParametersBase
    {
        
    }

    [Preserve]
    public class CreateChallengeGoalOptionalParameters : OptionalParametersBase
    {
        
    }

    [Preserve]
    public class DeleteChallengeOptionalParameters : OptionalParametersBase
    {
        
    }

    [Preserve]
    public class DeleteChallengeGoalOptionalParameters : OptionalParametersBase
    {

    }

    [Preserve]
    public class DeleteTiedChallengeOptionalParameters : OptionalParametersBase
    {

    }

    [Preserve]
    public class GetChallengeOptionalParameters : OptionalParametersBase
    {

    }

    [Preserve]
    public class GetChallengeGoalOptionalParameters : OptionalParametersBase
    {
        
    }

    [Preserve]
    public class GetChallengeGoalsOptionalParameters : OptionalParametersBase
    {
        /// <summary>
        /// Sort returned entries by provided method.
        /// </summary>
        public ChallengeSortBy? SortBy = ChallengeSortBy.UpdatedAtDesc;

        /// <summary>
        /// Amount of entries to offset / traverse on the pagination system.
        /// </summary>
        public int? Offset = 0;

        /// <summary>
        /// Amount of entries to display per page on the pagination system.
        /// </summary>
        public int? Limit = 20;
    }

    [Preserve]
    public class GetChallengePeriodsOptionalParameters : OptionalParametersBase
    {
        /// <summary>
        /// Amount of entries to offset / traverse on the pagination system.
        /// </summary>
        public int? Offset = 0;

        /// <summary>
        /// Amount of entries to display per page on the pagination system.
        /// </summary>
        public int? Limit = 20;
    }

    [Preserve]
    public class GetUserRewardsOptionalParameters : OptionalParametersBase
    {
        /// <summary>
        /// Filter returned entries by their reward status.
        /// </summary>
        public ChallengeRewardStatus? RewardStatus = ChallengeRewardStatus.None;

        /// <summary>
        /// Sort returned entries by provided method.
        /// </summary>
        public ChallengeSortBy? SortBy = ChallengeSortBy.UpdatedAtDesc;

        /// <summary>
        /// Amount of entries to offset / traverse on the pagination system.
        /// </summary>
        public int? Offset = 0;

        /// <summary>
        /// Amount of entries to display per page on the pagination system.
        /// </summary>
        public int? Limit = 20;
    }

    [Preserve]
    public class RandomizeChallengeGoalsOptionalParameters : OptionalParametersBase
    {

    }

    [Preserve]
    public class UpdateChallengeOptionalParameters : OptionalParametersBase
    {

    }

    [Preserve]
    public class UpdateChallengeGoalOptionalParameters : OptionalParametersBase
    {

    }

    [Preserve]
    public class RecoverChallengeCycleOptionalParameters : OptionalParametersBase
    {

    }

    [Preserve]
    public class RestartChallengeStreakOptionalParameters : OptionalParametersBase
    {

    }

    [Preserve]
    public class GetUserChallengeProgressOptionalParameters : OptionalParametersBase
    {
        /// <summary>
        /// Only the progress of this goal.
        /// </summary>
        public string GoalCode;

        /// <summary>
        /// Only the goals with these tags.
        /// </summary>
        public string[] Tags;

        /// <summary>
        /// Progress of the period that contains this time instead of the current one.
        /// A Local time is converted to UTC; a time of Unspecified kind is taken as UTC.
        /// </summary>
        public DateTime? DateTime;

        /// <summary>
        /// Number of goals to skip.
        /// </summary>
        public int? Offset;

        /// <summary>
        /// Number of goals to return.
        /// </summary>
        public int? Limit;
    }

    [Preserve]
    public class GetFailedGrantsOptionalParameters : OptionalParametersBase
    {
        /// <summary>
        /// Only the rewards of this user.
        /// </summary>
        public string UserId;

        /// <summary>
        /// Only the rewards of this challenge.
        /// </summary>
        public string ChallengeCode;

        /// <summary>
        /// True for only the statistic grants of unknown outcome, false for only the others, null for both.
        /// </summary>
        public bool? Ambiguous;

        /// <summary>
        /// Number of rewards to skip.
        /// </summary>
        public int? Offset;

        /// <summary>
        /// Number of rewards to return.
        /// </summary>
        public int? Limit;
    }

    [Preserve]
    public class RegrantUserRewardsOptionalParameters : OptionalParametersBase
    {

    }

    [Preserve]
    public class ResolveUserFailedGrantsOptionalParameters : OptionalParametersBase
    {

    }

    [Preserve]
    public class FixUserStreakOptionalParameters : OptionalParametersBase
    {

    }
}