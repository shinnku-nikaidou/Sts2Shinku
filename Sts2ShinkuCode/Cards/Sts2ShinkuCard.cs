using BaseLib.Abstracts;
using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace Sts2Shinku.Sts2ShinkuCode.Cards;

public abstract class Sts2ShinkuCard : CardModel, ICustomModel
{
    protected Sts2ShinkuCard(int cost, CardType type, CardRarity rarity, TargetType target)
        : base(cost, type, rarity, target)
    {
        CustomContentDictionary.AddModel(GetType());
    }
}
