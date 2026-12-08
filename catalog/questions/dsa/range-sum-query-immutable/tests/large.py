"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
Q = 10_000


def random_queries(rng):
    nums = [rng.int(-100_000, 100_000) for _ in range(N)]
    inputs = [[nums]]
    for _ in range(Q):
        left = rng.int(0, N - 1)
        inputs.append([left, rng.int(left, N - 1)])
    return {"calls": ["NumArray"] + ["sum_range"] * Q, "inputs": inputs}


def edge_queries(rng):
    # Extreme values in alternation, and every query runs from the first few cells to the last few.
    nums = [100_000 if i % 2 else -100_000 for i in range(N)]
    inputs = [[nums]]
    for _ in range(Q):
        inputs.append([rng.int(0, 9), rng.int(N - 10, N - 1)])
    return {"calls": ["NumArray"] + ["sum_range"] * Q, "inputs": inputs}


def ramp_queries(rng):
    nums = [-100_000 + (i * 200_000) // N for i in range(N)]
    inputs = [[nums]]
    for _ in range(Q):
        left = rng.int(0, N - 1)
        inputs.append([left, rng.int(left, N - 1)])
    return {"calls": ["NumArray"] + ["sum_range"] * Q, "inputs": inputs}
