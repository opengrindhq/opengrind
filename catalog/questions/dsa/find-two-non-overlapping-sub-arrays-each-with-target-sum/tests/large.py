"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def all_thousands(rng):
    return {"arr": [1000] * N, "target": 2000}


def all_ones(rng):
    return {"arr": [1] * N, "target": 1}


def random_window(rng):
    # The target is the sum of one short run, so at least one matching run exists.
    arr = [rng.int(1, 1000) for _ in range(N)]
    start = rng.int(0, N - 50)
    length = rng.int(1, 50)
    return {"arr": arr, "target": sum(arr[start:start + length])}


def random_none(rng):
    # The whole array sums to about 50 million, so a target of 100 million can never be reached.
    return {"arr": [rng.int(1, 1000) for _ in range(N)], "target": 100_000_000}
