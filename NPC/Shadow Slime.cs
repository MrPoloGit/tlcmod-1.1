public static bool SpawnNPC(int x, int y, int playerID)
{
    return Main.hardMode && Main.tile[x, y].active && (Main.tile[x, y].type == 22 || Main.tile[x, y].type == 23 || Main.tile[x, y].type == 25 || Main.tile[x, y].type == 112) && Main.rand.Next(9) == 0;
}

public void NPCLoot()
{
	Dust.NewDust(npc.position, npc.width, npc.height, 4, 0.2f, 0.2f, 100, default(Color), 1f);
	Dust.NewDust(npc.position, npc.width, npc.height, 4, 0.2f, 0.2f, 100, default(Color), 1f);
	Dust.NewDust(npc.position, npc.width, npc.height, 4, 0.2f, 0.2f, 100, default(Color), 1f);
}
