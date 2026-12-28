using System;
using System.IO;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Sanctuary.Game.Helpers;
using Sanctuary.Game.Resources;

namespace Sanctuary.Game.Tests;

[TestClass]
public sealed class StyleCardItemTypeTests
{
    [TestMethod]
    public void StyleCardItemType_MatchesTheItemData()
    {
        var resources = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../Resources"));
        var items = new ClientItemDefinitionCollection(NullLogger.Instance);

        Assert.IsTrue(items.Load(Path.Combine(resources, "ClientItemDefinitions.json")));

        Assert.AreEqual(ItemDefinitionHelper.StyleCardItemType, items[6826].Type, "Hair Style Card");
        Assert.AreEqual(ItemDefinitionHelper.StyleCardItemType, items[35950].Type, "Hair Color Card");
        Assert.AreEqual(ItemDefinitionHelper.StyleCardItemType, items[35982].Type, "Eye Color Card");
        Assert.AreEqual(ItemDefinitionHelper.StyleCardItemType, items[17593].Type, "Face Paint Card");

        Assert.AreEqual(ItemDefinitionHelper.CustomizationItemType, items[22946].Type, "Halloween Flooring");
    }
}
