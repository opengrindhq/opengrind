"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

WIZARDS = 5000
POTIONS = 5000


def random_potions(rng):
    return {
        "skill": [rng.int(1, 5000) for _ in range(WIZARDS)],
        "mana": [rng.int(1, 5000) for _ in range(POTIONS)],
    }


def equal_load(rng):
    return {"skill": [5000] * WIZARDS, "mana": [5000] * POTIONS}


def rising_skill(rng):
    # Later wizards are slower, and later potions need less mana, so the best gap moves around the line.
    return {
        "skill": [i + 1 for i in range(WIZARDS)],
        "mana": [5000 - i for i in range(POTIONS)],
    }
