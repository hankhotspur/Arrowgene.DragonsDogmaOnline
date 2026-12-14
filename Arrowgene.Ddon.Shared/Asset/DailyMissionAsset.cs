using Arrowgene.Ddon.Shared.Entity.Structure;
using Arrowgene.Ddon.Shared.Model;
using System;
using System.Collections.Generic;

namespace Arrowgene.Ddon.Shared.Asset
{
	/// TODO: Five weeks and custom periods
    public enum DailyMissionPeriod
    {
        Daily,
        Weekly
    }

    public enum DailyMissionListType
    {
        DailyMission,
        SpecialReward,
        TimeEvent
    }

    public class DailyMissionReward
    {
        public uint ItemId { get; set; }
        public uint Amount { get; set; }

        public CDataDailyMissionRewardItem ToCData()
        {
            return new() { ItemId = ItemId, Num = Amount };
        }
    }

    public class DailyMissionWalletReward
    {
        public WalletType Type { get; set; }
        public uint Value { get; set; }
    }

    public class DailyMissionMailCourseReward
    {
        public ulong AttachmentId { get; set; }
        public bool IsReceived { get; set; }
        public uint OptionCourseId { get; set; }
        public uint OptionCourseLineupId { get; set; }
        public uint Time { get; set; }
        public string DisplayName { get; set; } = string.Empty;

        public CDataMailOptionCourseInfo ToCData()
        {
            return new()
            {
                AttachmentInfo = new() { AttachmentId = AttachmentId, IsReceived = IsReceived },
                OptionCourseId = OptionCourseId,
                OptionCourseLineupId = OptionCourseLineupId,
                Time = Time
            };
        }
    }

    public class DailyMission
    {
        public DailyMission()
        {
            ItemList = new List<DailyMissionReward>();
            WalletList = new List<DailyMissionWalletReward>();
            Title = string.Empty;
            IconUrl = string.Empty;
            ImageUrl = string.Empty;
            RewardCode = string.Empty;
        }

        public uint MissionId { get; set; }
        public uint Objective { get; set; }
        public uint Goal { get; set; }
        public uint SortNo { get; set; }
        public uint Unk0 { get; set; } = 999;
        public DailyMissionPeriod Period { get; set; }
        public DailyMissionListType ListType { get; set; }
        public List<DailyMissionReward> ItemList { get; set; }
        public List<DailyMissionWalletReward> WalletList { get; set; }
        public List<CDataMailItemInfo> MailItemList { get; set; } = new();
        public List<CDataMailGPInfo> MailGPList { get; set; } = new();
        public List<DailyMissionMailCourseReward> MailCourseList { get; set; } = new();
        public List<CDataMailLegendPawnInfo> MailLegendPawnList { get; set; } = new();
        public string RewardCode { get; set; }
        public string Title { get; set; }
        public string IconUrl { get; set; }
        public string ImageUrl { get; set; }

        public CDataDailyMission ToCData(DateTimeOffset begin, DateTimeOffset end, uint progress, DailyMissionState state)
        {
            var obj = new CDataDailyMission()
            {
                MissionId = MissionId,
                Objective = Objective,
                Goal = Goal,
                Title = Title,
                IconUrl = IconUrl,
                ImageUrl = ImageUrl,
                Progress = progress,
                State = (byte)state,
                Begin = begin,
                End = end,
                SortNo = SortNo,
                MissionDetail = new CDataDailyMissionReward()
                {
                    MissionId = MissionId,
                    Unk0 = Unk0,
                    Unk1 = DateTimeOffset.FromUnixTimeSeconds(0),
                    Unk2 = DateTimeOffset.FromUnixTimeSeconds(0),
                    UnkString = RewardCode,
                    AttachmentList = new CDataMailAttachmentList()
                }
            };

            foreach (var reward in ItemList)
            {
                obj.MissionDetail.ItemList.Add(reward.ToCData());
            }

            foreach (var reward in WalletList)
            {
                obj.MissionDetail.WalletPointList.Add(new CDataDailyMissionRewardWallet()
                {
                    Type = reward.Type,
                    Value = reward.Value
                });
            }

            obj.MissionDetail.AttachmentList.ItemList.AddRange(MailItemList);
            obj.MissionDetail.AttachmentList.GPList.AddRange(MailGPList);
            obj.MissionDetail.AttachmentList.LegendPawnList.AddRange(MailLegendPawnList);
            foreach (var course in MailCourseList)
            {
                obj.MissionDetail.AttachmentList.OptionCourseList.Add(course.ToCData());
            }

            return obj;
        }

        public CDataDailyMissionCourseRewardList ToCourseRewardInfo()
        {
            var result = new CDataDailyMissionCourseRewardList() { MissionId = MissionId };
            foreach (var course in MailCourseList)
            {
                result.CourseRewardList.Add(new CDataDailyMissionCourseReward()
                {
                    CourseInfo = course.ToCData(),
                    DisplayName = course.DisplayName
                });
            }
            return result;
        }
    }

    public class DailyMissionAsset
    {
        public DailyMissionAsset()
        {
            DailyMissions = new List<DailyMission>();
            SpecialRewards = new List<DailyMission>();
            TimeEvents = new List<DailyMission>();
        }

        public List<DailyMission> DailyMissions { get; set; }
        public List<DailyMission> SpecialRewards { get; set; }
        public List<DailyMission> TimeEvents { get; set; }

        public uint ResetHour { get; set; } = 5;
        public DayOfWeek WeeklyResetDay { get; set; } = DayOfWeek.Monday;

        public (DateTimeOffset Begin, DateTimeOffset End) GetPeriod(DailyMissionPeriod period, DateTimeOffset now)
        {
            var resetToday = new DateTimeOffset(
                now.Year, now.Month, now.Day,
                (int)ResetHour, 0, 0, now.Offset);

            if (period == DailyMissionPeriod.Daily)
            {
                var begin = (now < resetToday) ? resetToday.AddDays(-1) : resetToday;
                return (begin, begin.AddDays(1));
            }

            int daysSinceReset = ((int)now.DayOfWeek - (int)WeeklyResetDay + 7) % 7;
            var weekBegin = resetToday.AddDays(-daysSinceReset);
            if (now < weekBegin)
            {
                weekBegin = weekBegin.AddDays(-7);
            }

            return (weekBegin, weekBegin.AddDays(7));
        }
    }
}
