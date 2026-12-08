"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 3000


def large_random(rng):
    return {"arr": [rng.int(1, 1000) for _ in range(N)], "k": rng.int(1, 999)}


def large_all_max(rng):
    # Every value at the limit with K at its top: every pair counts, giving the largest possible total.
    return {"arr": [1000] * N, "k": 999}


def large_steps(rng):
    # Values climb from 1 to 1000, about three copies each, with K = 1, so only equal values pair.
    return {"arr": [1 + i * 1000 // N for i in range(N)], "k": 1}
