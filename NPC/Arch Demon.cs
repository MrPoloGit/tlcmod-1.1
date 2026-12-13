public static bool SpawnNPC(int x, int y, int playerID)
{
    return y > Main.maxTilesY - 190 && Main.rand.Next(20) == 0;
}

public void AI()
{
    npc.AI(true);
    npc.ai[0] += 1f;
    if (npc.ai[0] == 20f || npc.ai[0] == 40f || npc.ai[0] == 60f || npc.ai[0] == 80f)
    {
        if (Main.netMode != 1 && Collision.CanHit(npc.position, npc.width, npc.height, Main.player[npc.target].position, Main.player[npc.target].width, Main.player[npc.target].height))
        {
            Player player = Main.player[npc.target];
            Vector2 center = new Vector2(npc.position.X + npc.width * 0.5f, npc.position.Y + npc.height * 0.5f);
            Vector2 velocity = new Vector2(player.position.X + 10f - center.X + Main.rand.Next(-100, 101), player.position.Y + 21f - center.Y + Main.rand.Next(-100, 101));
            if (velocity.Length() > 0f)
            {
                velocity.Normalize();
                velocity *= 0.2f;
                int i = Projectile.NewProjectile(center.X, center.Y, velocity.X, velocity.Y, 44, 21, 0f, Main.myPlayer);
                if (i >= 0) Main.projectile[i].timeLeft = 300;
                npc.netUpdate = true;
            }
        }
    }
    else if (npc.ai[0] >= 300f + Main.rand.Next(300))
    {
        npc.ai[0] = 0f;
    }
}

public void NPCLoot()
{
    Gore.NewGore(npc.position, npc.velocity, "Arch Demon Gore 1", 1.1f, -1);
    Gore.NewGore(npc.position, npc.velocity, "Arch Demon Gore 2", 1.1f, -1);
}
