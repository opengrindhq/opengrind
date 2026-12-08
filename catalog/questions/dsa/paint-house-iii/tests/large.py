"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 100
N = 20


def random_row(rng):
    # Most houses are free, some are already painted, and the target leaves room for a real choice.
    houses = [rng.int(1, N) if rng.int(0, 3) == 0 else 0 for _ in range(M)]
    cost = [[rng.int(1, 10_000) for _ in range(N)] for _ in range(M)]
    return {"houses": houses, "cost": cost, "m": M, "n": N, "target": rng.int(20, 40)}


def full_row(rng):
    # Every house free, every price at the limit, and a run for every house: the answer is the largest sum.
    return {"houses": [0] * M, "cost": [[10_000] * N for _ in range(M)], "m": M, "n": N, "target": M}


def single_run_row(rng):
    # Every house free and one run wanted: the cheapest single colour for the whole row.
    return {"houses": [0] * M, "cost": [[rng.int(1, 10_000) for _ in range(N)] for _ in range(M)], "m": M, "n": N, "target": 1}
