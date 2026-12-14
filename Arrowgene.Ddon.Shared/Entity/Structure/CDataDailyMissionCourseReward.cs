using Arrowgene.Buffers;

namespace Arrowgene.Ddon.Shared.Entity.Structure
{
    public class CDataDailyMissionCourseReward
    {
        public CDataMailOptionCourseInfo CourseInfo { get; set; } = new();
        public string DisplayName { get; set; } = string.Empty;

        public class Serializer : EntitySerializer<CDataDailyMissionCourseReward>
        {
            public override void Write(IBuffer buffer, CDataDailyMissionCourseReward obj)
            {
                WriteEntity(buffer, obj.CourseInfo);
                WriteMtString(buffer, obj.DisplayName);
            }

            public override CDataDailyMissionCourseReward Read(IBuffer buffer)
            {
                CDataDailyMissionCourseReward obj = new CDataDailyMissionCourseReward();

                obj.CourseInfo = ReadEntity<CDataMailOptionCourseInfo>(buffer);
                obj.DisplayName = ReadMtString(buffer);

                return obj;
            }
        }
    }
}