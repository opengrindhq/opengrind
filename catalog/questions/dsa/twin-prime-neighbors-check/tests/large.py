"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def dense_queries(rng):
    # Queries packed near the upper limit, where the neighbours are the largest numbers checked.
    return {"queries": [rng.int(999000, 1000000) for _ in range(1000)]}


def even_queries(rng):
    # Only even numbers: every neighbour is odd, so the checks need real lookups.
    return {"queries": [rng.int(1, 500000) * 2 for _ in range(1000)]}


def small_queries(rng):
    # Small values repeated many times across the list.
    return {"queries": [rng.int(2, 50) for _ in range(1000)]}
