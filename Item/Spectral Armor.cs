public void Effects(Player player) {
    player.magicDamage += 0.05f;
    player.magicCrit += 10;
    player.manaCost -= 0.1f;
}

public void SetBonus(Player player) {
	player.setBonus = "23% reduced mana usage";
    player.manaCost -= 0.23f;
    player.ShadowAura = true;
}