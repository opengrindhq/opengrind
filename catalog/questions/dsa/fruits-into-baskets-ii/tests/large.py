"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_fruits(rng):
    fruits = [rng.int(1, 1000) for _ in range(100)]
    baskets = [rng.int(1, 1000) for _ in range(100)]
    return {"fruits": fruits, "baskets": baskets}


def all_fit(rng):
    fruits = [rng.int(1, 1000) for _ in range(100)]
    return {"fruits": fruits, "baskets": [1000] * 100}


def exact_ladder(rng):
    # Fruit k needs exactly basket k, so every fruit type finds its own basket.
    ladder = list(range(1, 101))
    return {"fruits": list(ladder), "baskets": list(ladder)}
