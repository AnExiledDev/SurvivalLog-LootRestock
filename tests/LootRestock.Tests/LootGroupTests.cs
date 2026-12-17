using System.Collections.Generic;
using LootRestock.Core;
using Xunit;

namespace LootRestock.Tests;

public class LootGroupTests
{
    [Fact]
    public void A_container_with_a_shared_loot_group_gets_random_loot_for_every_character()
    {
        for (var character = 1; character <= 5; character++)
        {
            Assert.True(OwnLootGroup.Has(shared: 3101, p1: 0, p2: 0, p3: 0, p4: 0, character));
        }
    }

    [Fact]
    public void A_group_for_one_character_counts_only_for_that_character()
    {
        Assert.True(OwnLootGroup.Has(shared: 0, p1: 0, p2: 4102, p3: 0, p4: 0, character: 2));
        Assert.False(OwnLootGroup.Has(shared: 0, p1: 0, p2: 4102, p3: 0, p4: 0, character: 3));
    }

    [Fact]
    public void The_veterans_own_loot_group_counts_for_him_and_nobody_else()
    {
        // The Veteran is survivor 4, and AgentManager.HasLootGroupForPlayer reads LootRandomGroupId_P4 for him.
        Assert.True(OwnLootGroup.Has(shared: 0, p1: 0, p2: 0, p3: 0, p4: 4104, character: 4));
        Assert.False(OwnLootGroup.Has(shared: 0, p1: 0, p2: 0, p3: 0, p4: 4104, character: 3));
        Assert.False(OwnLootGroup.Has(shared: 0, p1: 0, p2: 0, p3: 0, p4: 4104, character: 5));
    }

    [Fact]
    public void Furniture_with_no_loot_group_gets_no_random_loot()
    {
        // When you play as the cat, the game's group pick gives every furniture the same group. The game still fills only
        // furniture with a group of its own, so a lamp or a cabinet of fixed items must not get random loot there.
        Assert.False(OwnLootGroup.Has(shared: 0, p1: 0, p2: 0, p3: 0, p4: 0, character: 1));
        Assert.False(OwnLootGroup.Has(shared: 0, p1: 0, p2: 0, p3: 0, p4: 0, character: 0));
    }
}

public class LocationNameTests
{
    [Fact]
    public void The_suburban_equipment_base_has_a_name_and_uses_the_other_locations_range()
    {
        var settings = new RestockSettings(true, 0.5, new Dictionary<int, DayRange>(), new DayRange(2, 2));

        Assert.Equal("Suburban Equipment Base", Locations.NameOf(1006));
        Assert.DoesNotContain(Locations.Known, l => l.MapId == 1006);
        Assert.Equal(new DayRange(2, 2), settings.RangeFor(1006));
    }

    [Fact]
    public void A_location_the_mod_does_not_know_is_named_by_its_id()
    {
        Assert.Equal("location 1099", Locations.NameOf(1099));
        Assert.Equal("Tech Company", Locations.NameOf(1003));
    }
}
