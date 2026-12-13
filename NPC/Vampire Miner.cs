public static bool SpawnNPC(int x, int y, int playerID)
{
    Player p = Main.player[playerID];
    return y > Main.rockLayer && y < Main.maxTilesY - 190 &&
           !p.zoneDungeon && !p.zoneEvil && !p.zoneHoly && !p.zoneJungle && !p.zoneMeteor &&
           Main.rand.Next(30) == 0;
}

// public void UpdateNPC(int i)
// {
//     // Need to add light to the vampire miner
// }

public void NPCLoot()
{
    Gore.NewGore(npc.position, npc.velocity, "Vampire Miner Gore 1", 1.1f, -1);
	Gore.NewGore(npc.position, npc.velocity, "Vampire Miner Gore 2", 1.1f, -1);
    Gore.NewGore(npc.position, npc.velocity, "Vampire Miner Gore 3", 1.1f, -1);
    Dust.NewDust(npc.position, npc.height, npc.width, 4, 0.2f, 0.2f, 100, default(Color), 1f);
	Dust.NewDust(npc.position, npc.height, npc.width, 4, 0.2f, 0.2f, 100, default(Color), 1f);
	Dust.NewDust(npc.position, npc.height, npc.width, 4, 0.2f, 0.2f, 100, default(Color), 1f);
}