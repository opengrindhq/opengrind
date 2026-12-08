"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 5000


def _nearly_sorted(rng, k):
    # Distinct increasing values up to 10^9, shuffled inside blocks of k + 1,
    # so no value moves more than k places from its sorted spot.
    vals = [i * 200000 + rng.int(1, 200000) for i in range(N)]
    arr = []
    for start in range(0, N, k + 1):
        block = vals[start:start + k + 1]
        rng.shuffle(block)
        arr.extend(block)
    return arr


def max_k_one(rng):
    return {"arr": _nearly_sorted(rng, 1), "k": 1}


def max_k_half(rng):
    return {"arr": _nearly_sorted(rng, 2500), "k": 2500}


def max_k_whole(rng):
    return {"arr": _nearly_sorted(rng, 4999), "k": 4999}
