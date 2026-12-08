"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_cities(rng):
    # 100 distinct positions 1 to 100, in random order, with a random start and finish.
    positions = rng.sample(list(range(1, 101)), 100)
    return {"locations": positions, "start": rng.int(0, 99), "finish": rng.int(0, 99), "fuel": 200}


def line_cities(rng):
    # Cities 1 to 100 in a row: a move can be short, so there are very many routes to count.
    return {"locations": list(range(1, 101)), "start": 0, "finish": 99, "fuel": 200}


def spread_cities(rng):
    # Cities packed near the top of the range, so every move costs far more fuel than there is.
    return {"locations": [1_000_000_000 - i * 7_919 for i in range(100)], "start": 5, "finish": 60, "fuel": 200}
