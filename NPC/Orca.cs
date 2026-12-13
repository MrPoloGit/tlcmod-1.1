public static bool SpawnNPC(int x, int y, int playerID)
{
    return Main.tile[x, y].active && (Main.tile[x, y].type == 53) && Main.tile[x, y - 1].liquid > 0 && (x < 250 || x > Main.maxTilesX - 250) && y < Main.rockLayer && Main.rand.Next(16) == 0;
}

public void NPCLoot()
{
    Gore.NewGore(npc.position, npc.velocity, "Orca Gore 1", 1.1f, -1);
    Gore.NewGore(npc.position, npc.velocity, "Orca Gore 2", 1.1f, -1);
    Gore.NewGore(npc.position, npc.velocity, "Orca Gore 3", 1.1f, -1);
    Gore.NewGore(npc.position, npc.velocity, "Orca Gore 4", 1.1f, -1);
}
