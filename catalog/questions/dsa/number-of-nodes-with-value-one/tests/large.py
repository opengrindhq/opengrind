"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def large_random(rng):
    return {"n": N, "queries": [rng.int(1, N) for _ in range(N)]}


def large_few_targets(rng):
    # Only ten labels get queried, so many repeats cancel in pairs.
    queries = [rng.int(1, 10) for _ in range(N)]
    rng.shuffle(queries)
    return {"n": N, "queries": queries}


def large_leaves(rng):
    # Labels above n // 2 have no children, so these are all the leaves; each is queried once.
    leaves = list(range(N // 2 + 1, N + 1))
    rng.shuffle(leaves)
    return {"n": N, "queries": leaves}
