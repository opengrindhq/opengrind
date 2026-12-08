"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

DAYS = 1_000_000_000


def random_big(rng):
    # 50,000 flowers with random start and end days, and 50,000 people on random days.
    flowers = []
    for _ in range(50_000):
        start = rng.int(1, DAYS - 1)
        flowers.append([start, rng.int(start, DAYS)])
    return {"flowers": flowers, "people": [rng.int(1, DAYS) for _ in range(50_000)]}


def identical_big(rng):
    # 50,000 copies of the same flower, which is in bloom on every day, and 50,000 people at random days.
    return {"flowers": [[1, DAYS] for _ in range(50_000)], "people": [rng.int(1, DAYS) for _ in range(50_000)]}
