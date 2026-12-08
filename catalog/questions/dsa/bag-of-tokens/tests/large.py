"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_tokens(rng):
    tokens = [rng.int(0, 9_999) for _ in range(1000)]
    return {"tokens": tokens, "power": rng.int(0, 9_999)}


def pricey_tokens(rng):
    # Most tokens cost more than the starting power, so the bag is mostly out of reach.
    tokens = [rng.int(5_000, 9_999) for _ in range(1000)]
    return {"tokens": tokens, "power": 9_999}


def balanced_tokens(rng):
    tokens = [rng.int(0, 100) for _ in range(500)] + [rng.int(9_000, 9_999) for _ in range(500)]
    rng.shuffle(tokens)
    return {"tokens": tokens, "power": rng.int(0, 9_999)}
