using Arrowgene.Buffers;
using Arrowgene.Ddon.Shared.Model;
using System;
using System.Collections.Generic;

namespace Arrowgene.Ddon.Shared.Entity.Structure
{
    public class CDataDailyMissionCourseRewardList
    {
        public uint MissionId { get; set; }
        public List<CDataDailyMissionCourseReward> CourseRewardList { get; set; } = [];

        public class Serializer : EntitySerializer<CDataDailyMissionCourseRewardList>
        {
            public override void Write(IBuffer buffer, CDataDailyMissionCourseRewardList obj)
            {
                WriteUInt32(buffer, obj.MissionId);
                WriteEntityList(buffer, obj.CourseRewardList);
            }

            public override CDataDailyMissionCourseRewardList Read(IBuffer buffer)
            {
                CDataDailyMissionCourseRewardList obj = new CDataDailyMissionCourseRewardList();

                obj.MissionId = ReadUInt32(buffer);
                obj.CourseRewardList = ReadEntityList<CDataDailyMissionCourseReward>(buffer);

                return obj;
            }
        }
    }
}