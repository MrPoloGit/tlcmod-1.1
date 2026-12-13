public static bool SpawnNPC(int x, int y, int playerID)
{
    return Main.tile[x, y].active && (Main.tile[x, y].type == 60) && Main.rand.Next(16) == 0;
}

public void AI()
{
    // Anchor the plant to the tile it spawned on (vanilla sets this only for its own spawns).
    if (npc.ai[0] == 0f && npc.ai[1] == 0f)
    {
        npc.ai[0] = (int)((npc.position.X + npc.width / 2) / 16f);
        npc.ai[1] = (int)((npc.position.Y + npc.height) / 16f) + 1;
    }
    npc.AI(true);
}

public void NPCLoot()
{
    Gore.NewGore(npc.position, npc.velocity, "Dragon Snatcher Gore 1", 1.1f, -1);
    Gore.NewGore(npc.position, npc.velocity, "Dragon Snatcher Gore 2", 1.1f, -1);
}
