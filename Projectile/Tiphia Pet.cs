public void AI()
{
    Player p = Main.player[projectile.owner];
    if (!p.dead && p.HasBuff("Tiphia Buff") >= 0) projectile.timeLeft = 2;
    Vector2 target = new Vector2(p.position.X, p.position.Y - 48f);
    projectile.velocity = (projectile.velocity * 20f + (target - projectile.position) * 0.1f) / 21f;
    if (projectile.velocity.X != 0f) projectile.spriteDirection = Math.Sign(projectile.velocity.X);
    if (++projectile.frameCounter >= 8) { projectile.frameCounter = 0; projectile.frame = (projectile.frame + 1) % 3; }
}

public bool PreDraw(SpriteBatch spriteBatch)
{
    Texture2D t = Main.projectileTexture[projectile.type];
    int h = t.Height / 3;
    spriteBatch.Draw(t, projectile.position - Main.screenPosition + new Vector2(projectile.width * 0.5f, projectile.height * 0.5f),
        new Rectangle(0, projectile.frame * h, t.Width, h),
        Lighting.GetColor((int)(projectile.position.X / 16), (int)(projectile.position.Y / 16)),
        0f, new Vector2(t.Width * 0.5f, h * 0.5f), 1f,
        projectile.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
    return false;
}
