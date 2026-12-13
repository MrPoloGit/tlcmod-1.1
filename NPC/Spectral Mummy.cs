public static bool SpawnNPC(int x, int y, int playerID)
{
    return Main.hardMode && Main.tile[x, y].active && (Main.tile[x, y].type == 116) && Main.rand.Next(4) == 0;
}

public void NPCLoot()
{
	int D = Dust.NewDust(npc.position, npc.height, npc.width, 3, 1f, 1f, 100, default(Color), 1f);
	int D2 = Dust.NewDust(npc.position, npc.height, npc.width, 3, 1f, 1f, 100, default(Color), 1f);
	Main.dust[D].noGravity = true;
	Main.dust[D2].noGravity = true;
}