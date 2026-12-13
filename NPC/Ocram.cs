public float OcramSteer(float v, float want, float accel)
{
    if (v < want)
    {
        v += accel;
        if (v < 0f && want > 0f) v += accel;
    }
    else if (v > want)
    {
        v -= accel;
        if (v > 0f && want < 0f) v -= accel;
    }
    return v;
}

public float OcramTurn(float rot, float desired, float speed)
{
    if (rot < desired)
    {
        if ((double)(desired - rot) > Math.PI) rot -= speed;
        else rot += speed;
    }
    else if (rot > desired)
    {
        if ((double)(rot - desired) > Math.PI) rot += speed;
        else rot -= speed;
    }
    if (rot > desired - speed && rot < desired + speed) rot = desired;
    if (rot < 0f) rot += 6.283f;
    else if (rot > 6.283f) rot -= 6.283f;
    if (rot > desired - speed && rot < desired + speed) rot = desired;
    return rot;
}

public Vector2 OcramCenter()
{
    return new Vector2(npc.position.X + npc.width * 0.5f, npc.position.Y + npc.height * 0.5f);
}

public void OcramSpawnServant(Vector2 at, Vector2 vel)
{
    if (Main.netMode == 1) return;
    int n = NPC.NewNPC((int)at.X, (int)at.Y, Config.npcDefs.byName["Servant of Ocram"].type);
    if (n < 0 || n >= Main.npc.Length) return;
    Main.npc[n].velocity.X = vel.X;
    Main.npc[n].velocity.Y = vel.Y;
    if (Main.netMode == 2) NetMessage.SendData(23, -1, -1, "", n);
}

// Phase 1, state 0: hover 200 px above the player and fire at intervals.
public void OcramHover(float aimAngle)
{
    Vector2 center = OcramCenter();
    Vector2 player = Main.player[npc.target].position;
    float dx = player.X + 10f - center.X;
    float dy = player.Y + 21f - 200f - center.Y;
    float dist = (float)Math.Sqrt(dx * dx + dy * dy);
    float speed = 8f / dist;
    npc.velocity.X = OcramSteer(npc.velocity.X, dx * speed, 0.12f);
    npc.velocity.Y = OcramSteer(npc.velocity.Y, dy * speed, 0.12f);

    Vector2 spawnPoint = center;
    npc.ai[2] += 1f;
    if (npc.ai[2] >= 600f)
    {
        npc.ai[1] = 1f;
        npc.ai[2] = 0f;
        npc.ai[3] = 0f;
        npc.target = 255;
        npc.netUpdate = true;
    }
    else if (npc.position.Y + npc.height < player.Y && dist < 500f)
    {
        if (!Main.player[npc.target].dead) npc.ai[3] += 1f;
        if (npc.ai[3] >= 90f)
        {
            npc.TargetClosest(true);
            float fx = dx / dist * 9f;
            float fy = dy / dist * 9f;
            spawnPoint.X += fx * 15f;
            spawnPoint.Y += fy * 15f;
            Projectile.NewProjectile(spawnPoint.X, spawnPoint.Y, fx, fy, 100, 20, 0f, Main.myPlayer);
        }
        if (npc.ai[3] == 60f || npc.ai[3] == 70f || npc.ai[3] == 80f || npc.ai[3] == 90f)
        {
            npc.rotation = aimAngle;
            Vector2 target = Main.player[npc.target].position;
            float tx = target.X + 10f - spawnPoint.X;
            float ty = target.Y + 21f - spawnPoint.Y;
            float len = (float)Math.Sqrt(tx * tx + ty * ty);
            len = 5f / len;
            Vector2 vel = new Vector2(tx * len, ty * len);
            Vector2 at = spawnPoint + vel * 10f;
            OcramSpawnServant(at, vel);
            Main.PlaySound(3, (int)at.X, (int)at.Y, 0);
        }
        if (npc.ai[3] == 103f) npc.ai[3] = 0f;
    }
}

// Phase 1, state 1: lunge at the player.
public void OcramLunge(float aimAngle)
{
    npc.rotation = aimAngle;
    Vector2 center = OcramCenter();
    Vector2 player = Main.player[npc.target].position;
    float dx = player.X + 10f - center.X;
    float dy = player.Y + 21f - center.Y;
    float len = 6f / (float)Math.Sqrt(dx * dx + dy * dy);
    npc.velocity.X = dx * len;
    npc.velocity.Y = dy * len;
    npc.ai[1] = 2f;
}

// Phase 1, state 2: slow down after the lunge, then either lunge again or move on.
public void OcramRecover(float aimAngle)
{
    npc.ai[2] += 1f;
    if (npc.ai[2] >= 40f)
    {
        npc.velocity.X *= 0.98f;
        npc.velocity.Y *= 0.98f;
        if (npc.velocity.X > -0.1f && npc.velocity.X < 0.1f) npc.velocity.X = 0f;
        if (npc.velocity.Y > -0.1f && npc.velocity.Y < 0.1f) npc.velocity.Y = 0f;
    }
    else
    {
        npc.rotation = (float)Math.Atan2(npc.velocity.Y, npc.velocity.X) - 1.57f;
    }

    if (npc.ai[2] >= 150f)
    {
        npc.ai[3] += 1f;
        npc.ai[2] = 0f;
        npc.target = 255;
        npc.rotation = aimAngle;
        if (npc.ai[3] >= 3f)
        {
            npc.ai[1] = 0f;
            npc.ai[3] = 0f;
        }
        else
        {
            npc.ai[1] = 1f;
        }
    }
}

// Phase 1 ends at half life: spin and collapse (states 1 and 2 of ai[0]).
public void OcramDying()
{
    if (npc.ai[0] == 1f)
    {
        npc.ai[2] += 0.005f;
        if (npc.ai[2] > 0.5f) npc.ai[2] = 0.5f;
    }
    else
    {
        npc.ai[2] -= 0.005f;
        if (npc.ai[2] < 0f) npc.ai[2] = 0f;
    }
    npc.rotation += npc.ai[2];
    npc.ai[1] += 1f;
    if (npc.ai[1] == 100f)
    {
        npc.ai[0] += 1f;
        npc.ai[1] = 0f;
        if (npc.ai[0] == 3f)
        {
            npc.ai[2] = 0f;
        }
        else
        {
            Main.PlaySound(3, (int)npc.position.X, (int)npc.position.Y, 0);
            Main.PlaySound(15, (int)npc.position.X, (int)npc.position.Y, 0);
        }
    }
    npc.velocity.X *= 0.98f;
    npc.velocity.Y *= 0.98f;
    if (npc.velocity.X > -0.1f && npc.velocity.X < 0.1f) npc.velocity.X = 0f;
    if (npc.velocity.Y > -0.1f && npc.velocity.Y < 0.1f) npc.velocity.Y = 0f;
}

// Phase 2, state 0: hover below the player and fire fast eye shots.
public void OcramBarrageHover(float aimAngle)
{
    Vector2 center = OcramCenter();
    Vector2 player = Main.player[npc.target].position;
    float dx = player.X + 10f - center.X;
    float dy = player.Y + 21f - 120f - center.Y;
    float dist = (float)Math.Sqrt(dx * dx + dy * dy);
    float speed = 9f / dist;
    float tx = dx * speed;
    float ty = dy * speed;
    npc.velocity.X = OcramSteer(npc.velocity.X, tx, 0.2f);
    npc.velocity.Y = OcramSteer(npc.velocity.Y, ty, 0.2f);

    npc.ai[2] += 1f;
    if (npc.ai[2] >= 100f)
    {
        if (npc.ai[2] >= 200f)
        {
            npc.ai[1] = 1f;
            npc.ai[2] = 0f;
            npc.ai[3] = 0f;
            npc.target = 255;
            npc.netUpdate = true;
        }
        float sx = tx + Main.rand.Next(-40, 41) * 0.08f;
        float sy = ty + Main.rand.Next(-40, 41) * 0.08f;
        Vector2 shot = center + new Vector2(sx * 15f, sy * 15f);
        Projectile.NewProjectile(shot.X, shot.Y, sx, sy, 83, 45, 0f, Main.myPlayer);
    }
}

// Phase 2, state 1: lunge and fire a burst of ten eye shots.
public void OcramBlast(float aimAngle)
{
    Main.PlaySound(15, (int)npc.position.X, (int)npc.position.Y, 0);
    npc.rotation = aimAngle;
    Vector2 center = OcramCenter();
    Vector2 player = Main.player[npc.target].position;
    float dx = player.X + 10f - center.X;
    float dy = player.Y + 21f - center.Y;
    float dist = (float)Math.Sqrt(dx * dx + dy * dy);
    npc.velocity.X = dx / dist * 6.8f;
    npc.velocity.Y = dy / dist * 6.8f;

    float shotX = dx / dist * 6f + Main.rand.Next(-40, 41) * 0.08f;
    float shotY = dy / dist * 6f + Main.rand.Next(-40, 41) * 0.08f;
    Vector2 shot = center;
    for (int i = 1; i <= 10; i++)
    {
        shot.X += Main.rand.Next(-50, 50) * 2f;
        shot.Y += Main.rand.Next(-50, 50) * 2f;
        Projectile.NewProjectile(shot.X, shot.Y, shotX, shotY, 44, 45, 0f, Main.myPlayer);
    }
    npc.ai[1] = 2f;
}

// Phase 2, state 2: slow down and send servants at intervals.
public void OcramVolley(float aimAngle)
{
    npc.ai[2] += 1f;
    if (npc.ai[2] >= 40f)
    {
        if (npc.velocity.X > -0.1f && npc.velocity.X < 0.1f) npc.velocity.X = 0f;
        if (npc.velocity.Y > -0.1f && npc.velocity.Y < 0.1f) npc.velocity.Y = 0f;

        if (npc.ai[2] >= 135f)
        {
            npc.ai[3] += 1f;
            npc.ai[2] = 0f;
            npc.target = 255;
            npc.rotation = aimAngle;
            if (npc.ai[3] >= 3f)
            {
                npc.ai[1] = 0f;
                npc.ai[3] = 0f;
            }
            else
            {
                npc.ai[1] = 1f;
            }
        }

        if (npc.ai[2] == 100f || npc.ai[2] == 110f || npc.ai[2] == 120f || npc.ai[2] == 130f)
        {
            npc.rotation = aimAngle;
            Vector2 center = OcramCenter();
            Vector2 player = Main.player[npc.target].position;
            float dx = player.X + 10f - center.X;
            float dy = player.Y + 21f - center.Y;
            float len = 5f / (float)Math.Sqrt(dx * dx + dy * dy);
            Vector2 vel = new Vector2(dx * len, dy * len);
            OcramSpawnServant(center + vel * 10f, vel);
        }
    }
    else
    {
        npc.rotation = (float)Math.Atan2(npc.velocity.Y, npc.velocity.X) - 1.57f;
    }
}

public void AI()
{
    if (npc.target == 255 || Main.player[npc.target].dead || !Main.player[npc.target].active)
    {
        npc.TargetClosest(true);
    }
    Lighting.addLight((int)(npc.position.X / 16f), (int)(npc.position.Y / 16f), 1f, 1f, 1f);

    bool targetDead = Main.player[npc.target].dead;
    float aimX = npc.position.X + npc.width / 2 - Main.player[npc.target].position.X - 10f;
    float aimY = npc.position.Y + npc.height - 59f - Main.player[npc.target].position.Y - 21f;
    float aimAngle = (float)Math.Atan2(aimY, aimX) + 1.57f;
    if (aimAngle < 0f) aimAngle += 6.283f;
    else if (aimAngle > 6.283f) aimAngle -= 6.283f;

    float turnSpeed = 0f;
    if (npc.ai[0] == 0f && npc.ai[1] == 0f) turnSpeed = 0.02f;
    if (npc.ai[0] == 0f && npc.ai[1] == 2f && npc.ai[2] > 40f) turnSpeed = 0.05f;
    if (npc.ai[0] == 3f && npc.ai[1] == 0f) turnSpeed = 0.05f;
    if (npc.ai[0] == 3f && npc.ai[1] == 2f && npc.ai[2] > 40f) turnSpeed = 0.08f;
    npc.rotation = OcramTurn(npc.rotation, aimAngle, turnSpeed);

    if (Main.dayTime || targetDead)
    {
        npc.velocity.Y -= 0.04f;
        if (npc.timeLeft > 10) npc.timeLeft = 10;
        return;
    }

    if (npc.ai[0] == 0f)
    {
        if (npc.ai[1] == 0f) OcramHover(aimAngle);
        else if (npc.ai[1] == 1f) OcramLunge(aimAngle);
        else if (npc.ai[1] == 2f) OcramRecover(aimAngle);

        if (npc.life < npc.lifeMax / 2)
        {
            npc.ai[0] = 1f;
            npc.ai[1] = 0f;
            npc.ai[2] = 0f;
            npc.ai[3] = 0f;
            npc.netUpdate = true;
        }
        return;
    }

    if (npc.ai[0] == 1f || npc.ai[0] == 2f)
    {
        OcramDying();
        return;
    }

    npc.damage = 50;
    npc.defense = 0;
    if (npc.ai[1] == 0f) OcramBarrageHover(aimAngle);
    else if (npc.ai[1] == 1f) OcramBlast(aimAngle);
    else if (npc.ai[1] == 2f) OcramVolley(aimAngle);
}

public void NPCLoot()
{
    Gore.NewGore(npc.position, npc.velocity, "Ocram gore 1", 1.1f, -1);
    Gore.NewGore(npc.position, npc.velocity, "Ocram gore 2", 1.1f, -1);
    Gore.NewGore(npc.position, npc.velocity, "Ocram gore 3", 1.1f, -1);
    if (Main.rand.Next(3) == 0)
    {
        string[] armor = { "Dragon Mask", "Dragon Breastplate", "Dragon Greaves", "Titan Helmet", "Titan Mail", "Titan Leggings", "Spectral Headgear", "Spectral Armor", "Spectral Subligar" };
        string pick = armor[Main.rand.Next(armor.Length)];
        Item.NewItem((int)npc.position.X, (int)npc.position.Y, npc.width, npc.height, (int)Config.itemDefs.byName[pick].type);
    }
}
