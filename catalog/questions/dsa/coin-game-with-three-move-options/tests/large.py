"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def large_random_moves(rng):
    return {"n": N, "a": rng.int(2, 1000), "b": rng.int(2, 1000)}


def large_max_moves(rng):
    # Both move sizes at the limit, one just below the other.
    return {"n": N, "a": N, "b": N - 1}


def large_small_pair(rng):
    return {"n": N, "a": 2, "b": 3}
