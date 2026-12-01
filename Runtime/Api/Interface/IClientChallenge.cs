// Copyright (c) 2024 - 2025 AccelByte Inc. All Rights Reserved.
// This is licensed software from AccelByte Inc, for limitations
// and restrictions contact your company contract manager.

using AccelByte.Core;
using AccelByte.Models;
using System;

namespace AccelByte.Api.Interface
{
    public interface IClientChallenge
    {
        /// <summary>
        /// Send a request to get challenges.
        /// </summary>
        /// <param name="optionalParameters">Optional parameter to get challenges list</param>
        /// <param name="callback">Api Result Callback</param>
        public void GetChallenges(GetChallengesOptionalParamenters optionalParameters
            , ResultCallback<ChallengeResponse> callback);

        /// <summary>
        /// Send a request to get all challenges.
        /// </summary>
        /// <param name="callback">Api Result Callback</param>
        public void GetChallenges(ResultCallback<ChallengeResponse> callback);

        /// <summary>
        /// Send a request to get all scheduled goals for a specific challenge
        /// </summary>
        /// <param name="challengeCode">String code for the challenge to check scheduled goals for</param>
        /// <param name="callback">Api Result Callback</param>
        /// <param name="tags">Array of tag strings used to filter resulting goals list</param>
        /// <param name="offset">Number of scheduled goals to skip when returning goals list, defaults to 0</param>
        /// <param name="limit">Number of scheduled goals that should be included in the goals list, defaults to 20</param>
        public void GetScheduledChallengeGoals(string challengeCode
            , ResultCallback<GoalResponse> callback
            , string[] tags = null
            , int offset = 0
            , int limit = 20);

        /// <summary>
        /// Send a request to get current progress for a specific challenge
        /// </summary>
        /// <param name="challengeCode">String code for the challenge to check progress for</param>
        /// <param name="goalCode">String code for the specific challenge goal to get progress for</param>
        /// <param name="callback">Api Result Callback</param>
        /// <param name="offset">Number of scheduled goals to skip when returning goals list, defaults to 0</param>
        /// <param name="limit">Number of scheduled goals that should be included in the goals list, defaults to 20</param>
        public void GetChallengeProgress(string challengeCode
            , string goalCode
            , ResultCallback<GoalProgressionResponse> callback
            , int offset = 0
            , int limit = 20);

        /// <summary>
        /// Send a request to get progress for a specific challenge in a previous rotation cycle.
        /// </summary>
        /// <param name="challengeCode">String code for the challenge to check progress for</param>
        /// <param name="rotationIndex">Index for rotation, treat rotation as an array sorted by the start time of a rotation in descending manner. 
        /// 0 indicates current or latest active rotation. Increment the value to refer to specific past rotation</param>
        /// <param name="callback">Api Result Callback</param>
        /// <param name="goalCode">String code for the specific challenge goal to get progress for</param>
        /// <param name="offset"></param>
        /// <param name="limit"></param>
        public void GetChallengeProgress(string challengeCode
            , int rotationIndex
            , ResultCallback<GoalProgressionResponse> callback
            , string goalCode = ""
            , int offset = 0
            , int limit = 20);

        /// <summary>
        /// Send a request to get status of all challenge rewards
        /// </summary>
        /// <param name="status">Determines what specific rewards should be included in the response</param>
        /// <param name="callback">Api Result Callback</param>
        /// <param name="sortBy">Determines the order in which the rewards in the response are returned</param>
        /// <param name="offset">Number of rewards to skip when returning reward list, defaults to 0</param>
        /// <param name="limit">Number of rewards to include when returning reward list, defaults to 20</param>
        public void GetRewards(ChallengeRewardStatus status
            , ResultCallback<UserRewards> callback
            , ChallengeSortBy sortBy = ChallengeSortBy.UpdatedAtDesc
            , int offset = 0
            , int limit = 20);

        /// <summary>
        /// Send a request to claim a single reward
        /// </summary>
        /// <param name="rewardIDs">List of rewardID to be claimed</param>
        /// <param name="callback">Api Result Callback</param>
        /// <remarks>
        /// When only some rewards are granted the request fails with HTTP 422; read the granted and failed rewards
        /// with <see cref="ChallengePartialClaimError.TryParse"/>. The failed rewards stay owed as GRANT_FAILED.
        /// </remarks>
        public void ClaimReward(string[] rewardIDs
            , ResultCallback<UserReward[]> callback);

        /// <summary>
        /// Send a request to recover a missed cycle of a challenge. The cost is taken from the challenge config in its
        /// recovery currency, and the rewards of the cycle are granted at once. A cycle that cannot be recovered fails with
        /// <see cref="ErrorCode.ChallengeRecoveryNotAvailable"/>, a paid recovery the player cannot afford with
        /// <see cref="ErrorCode.ChallengeRecoveryInsufficientBalance"/>, and a recovery already running for the player with
        /// <see cref="ErrorCode.ChallengeRecoveryInProgress"/>.
        /// </summary>
        /// <param name="challengeCode">Code of the challenge</param>
        /// <param name="cycleStart">Start of the missed cycle, as listed in the Cycles or the Track.PendingBreak of the progress response.
        /// Null or unset fails with InvalidRequest. A Local time is converted to UTC; a time of Unspecified kind
        /// (for example from new DateTime(...)) is taken as UTC.</param>
        /// <param name="callback">Returns the granted rewards</param>
        /// <param name="optionalParameters">Optional parameters, can be null</param>
        public void RecoverCycle(string challengeCode
            , DateTime? cycleStart
            , ResultCallback<ChallengeRecoverCycleResponse> callback
            , RecoverChallengeCycleOptionalParameters optionalParameters = null);

        /// <summary>
        /// Send a request to start a held streak over. A streak break that can still be recovered is held; this ends the
        /// hold as a new run whose Day 1 is the held cycle. Without a held break it fails with
        /// <see cref="ErrorCode.ChallengeRecoveryNotAvailable"/>.
        /// </summary>
        /// <param name="challengeCode">Code of the streak challenge</param>
        /// <param name="callback">Returns the new run and step</param>
        /// <param name="optionalParameters">Optional parameters, can be null</param>
        public void RestartStreak(string challengeCode
            , ResultCallback<ChallengeStreakRestartResponse> callback
            , RestartChallengeStreakOptionalParameters optionalParameters = null);

        /// <summary>
        /// Send a request to attempt to evaluate the current user's challenge progress
        /// </summary>
        /// <param name="callback">ResultCallback if operation is successful or not</param>
        public void EvaluateChallengeProgress(ResultCallback callback);

        /// <summary>
        /// Send a request to attempt to evaluate the current user's challenge progress
        /// </summary>
        /// <param name="optionalParam">optional parameter to evaluate challenge progress</param>
        /// <param name="callback">ResultCallback if operation is successful or not</param>
        public void EvaluateChallengeProgress(EvaluateChallengeProgressOptionalParameters optionalParam, ResultCallback callback);

        /// <summary>
        /// List schedules of given challenge for specific user.
        /// </summary>
        /// <param name="challengeCode">Challenge code</param>
        /// <param name="optionalParams">Optional parameter to list challenge schedules.
        /// To query schedules prior to specific date time, use dateTime parameter.
        /// </param>
        /// <param name="callback">Api Result Callback</param>
        public void ListSchedules(string challengeCode
            , ChallengeListSchedulesOptionalParameters optionalParams
            , ResultCallback<ChallengeListSchedulesResponse> callback);

        /// <summary>
        /// List schedules of given challenge for specific user.
        /// </summary>
        /// <param name="challengeCode">Challenge code</param>
        /// <param name="callback">Api Result Callback</param>
        public void ListSchedules(string challengeCode
            , ResultCallback<ChallengeListSchedulesResponse> callback);

        /// <summary>
        /// List schedules of given goal in a challenge for specific user.
        /// </summary>
        /// <param name="challengeCode">Challenge code</param>
        /// <param name="goalCode">Goal code</param>
        /// <param name="optionalParams">Optional parameter to list challenge schedules</param>
        /// <param name="callback">Api Result Callback</param>
        public void ListScheduleByGoal(string challengeCode
            , string goalCode
            , ChallengeListScheduleByGoalOptionalParameters optionalParams
            , ResultCallback<ChallengeListScheduleByGoalResponse> callback);

        /// <summary>
        /// List schedules of given goal in a challenge for specific user.
        /// </summary>
        /// <param name="challengeCode">Challenge code</param>
        /// <param name="goalCode">Goal code</param>
        /// <param name="callback">Api Result Callback</param>
        public void ListScheduleByGoal(string challengeCode
            , string goalCode
            , ResultCallback<ChallengeListScheduleByGoalResponse> callback);
    }
}