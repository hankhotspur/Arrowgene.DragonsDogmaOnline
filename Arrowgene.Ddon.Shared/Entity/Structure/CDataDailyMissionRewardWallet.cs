using Arrowgene.Buffers;
using Arrowgene.Ddon.Shared.Model;

namespace Arrowgene.Ddon.Shared.Entity.Structure
{
    public class CDataDailyMissionRewardWallet
    {
        public WalletType Type { get; set; }
        public uint Value { get; set; }

        public class Serializer : EntitySerializer<CDataDailyMissionRewardWallet>
        {
            public override void Write(IBuffer buffer, CDataDailyMissionRewardWallet obj)
            {
                WriteUInt32(buffer, (uint)obj.Type);
                WriteUInt32(buffer, obj.Value);
            }

            public override CDataDailyMissionRewardWallet Read(IBuffer buffer)
            {
                CDataDailyMissionRewardWallet obj = new CDataDailyMissionRewardWallet();

                obj.Type = (WalletType)ReadUInt32(buffer);
                obj.Value = ReadUInt32(buffer);

                return obj;
            }
        }
    }
}