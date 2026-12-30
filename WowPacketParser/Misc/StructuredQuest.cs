using System.Collections.Generic;
using WowPacketParser.Enums;
using WowPacketParser.Proto;
using QuestObjective = WowPacketParser.Store.Objects.QuestObjective;
using QuestTemplate = WowPacketParser.Store.Objects.QuestTemplate;

namespace WowPacketParser.Misc
{
    public static class StructuredQuest
    {
        /// <summary>A quest of a client which has a list of objectives</summary>
        public static PacketQueryQuestResponse From(QuestTemplate quest, List<QuestObjective> objectives)
        {
            var response = Name(quest);
            foreach (var objective in objectives)
                Add(response, objective.Type ?? QuestRequirementType.CreatureKill, objective.ObjectID ?? 0, objective.Amount ?? 0, objective.Description);
            return response;
        }

        /// <summary>A quest of an old client: a few creatures or gameobjects, and items</summary>
        public static PacketQueryQuestResponse From(QuestTemplate quest)
        {
            var response = Name(quest);
            for (var i = 0; i < (quest.RequiredNpcOrGo?.Length ?? 0); ++i)
            {
                var text = quest.ObjectiveText != null && i < quest.ObjectiveText.Length ? quest.ObjectiveText[i] : null;
                var id = quest.RequiredNpcOrGo[i] ?? 0;
                if (id != 0 || !string.IsNullOrEmpty(text))
                    Add(response, id < 0 ? QuestRequirementType.GameObject : QuestRequirementType.CreatureKill, id < 0 ? -id : id, (int)(quest.RequiredNpcOrGoCount?[i] ?? 0), text);
            }
            for (var i = 0; i < (quest.RequiredItemID?.Length ?? 0); ++i)
            {
                if (quest.RequiredItemID[i] is > 0 and var item)
                    Add(response, QuestRequirementType.Item, (int)item, (int)(quest.RequiredItemCount?[i] ?? 0), null);
            }
            return response;
        }

        private static PacketQueryQuestResponse Name(QuestTemplate quest) => new() { QuestId = quest.ID.GetValueOrDefault(), Title = quest.LogTitle };

        private static void Add(PacketQueryQuestResponse response, QuestRequirementType type, int objectId, int amount, string description) =>
            response.Objectives.Add(new QueryQuestObjective { Type = (uint)type, ObjectId = objectId, Amount = amount, Description = description ?? "" });
    }
}
