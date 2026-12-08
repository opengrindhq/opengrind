"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_mix(rng):
    queries = []
    for _ in range(N):
        axis = rng.int(0, 1)
        index = rng.int(1, N)
        queries.append([rng.int(1, 2), axis, index])
    return {"m": N, "n": N, "queries": queries}


def flips_then_counts(rng):
    # First half flips every line at random, second half asks for counts.
    queries = []
    for _ in range(N // 2):
        queries.append([1, rng.int(0, 1), rng.int(1, N)])
    for _ in range(N // 2):
        queries.append([2, rng.int(0, 1), rng.int(1, N)])
    return {"m": N, "n": N, "queries": queries}


def single_row(rng):
    # One row, many columns: the row index is always 1.
    queries = []
    for _ in range(N):
        axis = rng.int(0, 1)
        index = 1 if axis == 0 else rng.int(1, N)
        queries.append([rng.int(1, 2), axis, index])
    return {"m": 1, "n": N, "queries": queries}
