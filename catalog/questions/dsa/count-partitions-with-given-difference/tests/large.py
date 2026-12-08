"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200


def random_values(rng):
    arr = [rng.int(0, 50) for _ in range(N)]
    # Keep the total plus the difference even, so the answer is not trivially zero.
    diff = sum(arr) % 2 + 2 * rng.int(0, 25)
    return {"arr": arr, "diff": diff}


def fifties(rng):
    return {"arr": [50] * N, "diff": 0}


def zeros(rng):
    return {"arr": [0] * N, "diff": 0}


def max_diff(rng):
    # The difference at its limit: the first group must take every position.
    return {"arr": [50] * N, "diff": 10_000}
