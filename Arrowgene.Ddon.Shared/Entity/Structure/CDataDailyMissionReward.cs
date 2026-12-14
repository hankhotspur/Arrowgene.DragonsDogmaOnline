using Arrowgene.Buffers;
using Arrowgene.Ddon.Shared.Model;
using System;
using System.Collections.Generic;

namespace Arrowgene.Ddon.Shared.Entity.Structure
{
    public class CDataDailyMissionReward
    {
        public uint MissionId { get; set; }
        public uint Unk0 { get; set; } // Always 999 or 0
        public DateTimeOffset Unk1 { get; set; }
        public DateTimeOffset Unk2 { get; set; }
        public List<CDataDailyMissionRewardItem> ItemList { get; set; } = [];
        public List<CDataDailyMissionRewardWallet> WalletPointList { get; set; } = [];
        public string UnkString { get; set; } = string.Empty;
        public CDataMailAttachmentList AttachmentList { get; set; } = new();

        public class Serializer : EntitySerializer<CDataDailyMissionReward>
        {
            public override void Write(IBuffer buffer, CDataDailyMissionReward obj)
            {
                WriteUInt32(buffer, obj.MissionId);
                WriteUInt32(buffer, obj.Unk0);
                WriteInt64(buffer, obj.Unk1.ToUnixTimeSeconds());
                WriteInt64(buffer, obj.Unk2.ToUnixTimeSeconds());
                WriteEntityList(buffer, obj.ItemList);
                WriteEntityList(buffer, obj.WalletPointList);
                WriteMtString(buffer, obj.UnkString);
                WriteEntity(buffer, obj.AttachmentList);
            }

            public override CDataDailyMissionReward Read(IBuffer buffer)
            {
                CDataDailyMissionReward obj = new CDataDailyMissionReward();

                obj.MissionId = ReadUInt32(buffer);
                obj.Unk0 = ReadUInt32(buffer);
                obj.Unk1 = DateTimeOffset.FromUnixTimeSeconds(ReadInt64(buffer));
                obj.Unk2 = DateTimeOffset.FromUnixTimeSeconds(ReadInt64(buffer));
                obj.ItemList = ReadEntityList<CDataDailyMissionRewardItem>(buffer);
                obj.WalletPointList = ReadEntityList<CDataDailyMissionRewardWallet>(buffer);
                obj.UnkString = ReadMtString(buffer);
                obj.AttachmentList = ReadEntity<CDataMailAttachmentList>(buffer);

                return obj;
            }
        }
    }
}