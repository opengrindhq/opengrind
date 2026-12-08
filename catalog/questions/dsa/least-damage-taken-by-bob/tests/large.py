"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def many_enemies(rng):
    # 100,000 enemies with a power of at least 3,000, so every enemy needs at most four attacks.
    n = 100000
    power = rng.int(3000, 10000)
    damage = [rng.int(1, 10000) for _ in range(n)]
    health = [rng.int(1, 10000) for _ in range(n)]
    return {"power": power, "damage": damage, "health": health}


def tough_enemies(rng):
    # 100,000 enemies and power 1 with low health: the most damage per enemy the scheme allows.
    n = 100000
    damage = [rng.int(1, 10000) for _ in range(n)]
    health = [rng.int(1, 10) for _ in range(n)]
    return {"power": 1, "damage": damage, "health": health}
