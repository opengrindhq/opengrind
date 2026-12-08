"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 8


def random_eight(rng):
    return {"strength": [rng.int(1, 1_000_000) for _ in range(N)], "k": rng.int(1, 10)}


def spread_eight(rng):
    # Strengths spread across the whole range from 1 to the limit, so the order matters a lot.
    values = [1, 1_000_000] + rng.sample(range(2, 999_999), N - 2)
    rng.shuffle(values)
    return {"strength": values, "k": rng.int(1, 10)}


def eight_max_k(rng):
    # The largest factor step, with strengths drawn from the top of the range.
    return {"strength": [rng.int(900_000, 1_000_000) for _ in range(N)], "k": 10}
