"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_row(rng):
    return {"height": [rng.int(1, 100) for _ in range(N)], "threshold": rng.int(1, 100)}


def alternating_row(rng):
    # Tall and short mountains take turns, so every tall mountain makes the next one stable.
    return {"height": [100 if i % 2 == 0 else 1 for i in range(N)], "threshold": 50}


def tallest_row(rng):
    # Every mountain at the limit, and a threshold just under it: every mountain but the first is stable.
    return {"height": [100] * N, "threshold": 99}
