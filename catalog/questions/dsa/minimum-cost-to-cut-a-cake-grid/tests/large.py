"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MAX_SIDE = 20


def random_cake(rng):
    # Large sides with a random price on every line.
    m = rng.int(15, MAX_SIDE)
    n = rng.int(15, MAX_SIDE)
    return {
        "m": m,
        "n": n,
        "horizontal_cut": [rng.int(1, 1_000) for _ in range(m - 1)],
        "vertical_cut": [rng.int(1, 1_000) for _ in range(n - 1)],
    }


def full_cake(rng):
    # The largest cake, with every line at the top price.
    return {
        "m": MAX_SIDE,
        "n": MAX_SIDE,
        "horizontal_cut": [1_000] * (MAX_SIDE - 1),
        "vertical_cut": [1_000] * (MAX_SIDE - 1),
    }
