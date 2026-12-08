"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_hand_a(rng):
    picks = rng.sample(list(range(52)), 5)
    return {
        "ranks": [p // 4 + 1 for p in picks],
        "suits": [chr(97 + p % 4) for p in picks],
    }


def random_hand_b(rng):
    picks = rng.sample(list(range(52)), 5)
    return {
        "ranks": [p // 4 + 1 for p in picks],
        "suits": [chr(97 + p % 4) for p in picks],
    }
