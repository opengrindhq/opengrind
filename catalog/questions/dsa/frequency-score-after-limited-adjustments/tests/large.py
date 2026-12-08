"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def spread_all(rng):
    # Values spread over the whole range, with a budget at the limit: every element can be changed.
    return {"nums": [rng.int(1, 10**9) for _ in range(10**5)], "k": 10**14}


def spread_some(rng):
    return {"nums": [rng.int(1, 10**9) for _ in range(10**5)], "k": rng.int(0, 10**13)}


def dense_values(rng):
    # Values from a small range, so many repeat, with a modest budget.
    return {"nums": [rng.int(1, 1000) for _ in range(10**5)], "k": rng.int(0, 10**6)}
