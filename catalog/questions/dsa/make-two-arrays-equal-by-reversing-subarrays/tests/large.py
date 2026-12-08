"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def shuffled_match(rng):
    # Same values in a different order: reachable by reversals, so the answer is true.
    target = [rng.int(1, 1000) for _ in range(N)]
    arr = list(target)
    rng.shuffle(arr)
    return {"target": target, "arr": arr}


def one_changed(rng):
    # One value in arr is replaced by a different value, so the counts can't match.
    target = [rng.int(1, 1000) for _ in range(N)]
    arr = list(target)
    k = rng.int(0, N - 1)
    arr[k] = arr[k] % 1000 + 1
    rng.shuffle(arr)
    return {"target": target, "arr": arr}


def all_ones(rng):
    # Every value equal and at the lowest limit.
    return {"target": [1] * N, "arr": [1] * N}
