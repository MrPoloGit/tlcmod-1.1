public static int WINDEX = ModWorld.AddWingByTextureName("Sparkly Wings Flying");

public void Effects(Player player)
{
    player.wings = WINDEX;
    Lighting.addLight((int)((player.position.X + player.width * 0.5f) / 16f), (int)((player.position.Y + player.height * 0.5f) / 16f), 0.8f, 0.9f, 1.0f);
}
