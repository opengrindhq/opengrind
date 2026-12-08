"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_ribbons(rng):
    return {"ribbons": [rng.int(1, 100_000) for _ in range(N)], "k": rng.int(1, 1_000_000)}


def all_max_ribbons(rng):
    # Every ribbon at the limit, and k at the limit: the answer is the length where the pieces just reach k.
    return {"ribbons": [100_000] * N, "k": 1_000_000_000}


def small_lengths_many(rng):
    return {"ribbons": [rng.int(1, 50) for _ in range(N)], "k": rng.int(100_000, 2_000_000)}
