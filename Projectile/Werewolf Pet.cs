public void AI()
{
    Player p = Main.player[projectile.owner];
    if (!p.dead && p.HasBuff("Werewolf Pet Buff") >= 0) projectile.timeLeft = 2;
    float dx = p.position.X - projectile.position.X;
    if (Vector2.Distance(p.position, projectile.position) > 600f) { projectile.position = p.position; projectile.velocity = Vector2.Zero; }
    if (Math.Abs(dx) > 48f) projectile.velocity.X = MathHelper.Clamp(projectile.velocity.X + Math.Sign(dx) * 0.2f, -4f, 4f);
    else projectile.velocity.X *= 0.8f;
    projectile.velocity.Y = Math.Min(projectile.velocity.Y + 0.4f, 10f);
    Vector2 old = projectile.velocity;
    projectile.velocity = Collision.TileCollision(projectile.position, projectile.velocity, projectile.width, projectile.height);
    if (projectile.velocity.X != old.X && projectile.velocity.Y == 0f) projectile.velocity.Y = -7f;
    if (projectile.velocity.X != 0f) projectile.spriteDirection = Math.Sign(projectile.velocity.X);
    if (++projectile.frameCounter >= 8) { projectile.frameCounter = 0; projectile.frame = (projectile.frame + 1) % 16; }
}

public bool PreDraw(SpriteBatch spriteBatch)
{
    Texture2D t = Main.projectileTexture[projectile.type];
    int h = t.Height / 16;
    spriteBatch.Draw(t, projectile.position - Main.screenPosition + new Vector2(projectile.width * 0.5f, projectile.height * 0.5f),
        new Rectangle(0, projectile.frame * h, t.Width, h),
        Lighting.GetColor((int)(projectile.position.X / 16), (int)(projectile.position.Y / 16)),
        0f, new Vector2(t.Width * 0.5f, h * 0.5f), 1f,
        projectile.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
    return false;
}
