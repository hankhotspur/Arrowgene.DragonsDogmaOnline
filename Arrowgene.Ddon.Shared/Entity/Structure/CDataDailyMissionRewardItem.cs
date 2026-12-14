using Arrowgene.Buffers;
using Arrowgene.Ddon.Shared.Model;

namespace Arrowgene.Ddon.Shared.Entity.Structure
{
    public class CDataDailyMissionRewardItem
    {
        public uint ItemId { get; set; }
        public uint Num { get; set; }

        public class Serializer : EntitySerializer<CDataDailyMissionRewardItem>
        {
            public override void Write(IBuffer buffer, CDataDailyMissionRewardItem obj)
            {
                WriteUInt32(buffer, obj.ItemId);
                WriteUInt32(buffer, obj.Num);
            }

            public override CDataDailyMissionRewardItem Read(IBuffer buffer)
            {
                CDataDailyMissionRewardItem obj = new CDataDailyMissionRewardItem();

                obj.ItemId = ReadUInt32(buffer);
                obj.Num = ReadUInt32(buffer);

                return obj;
            }
        }
    }
}