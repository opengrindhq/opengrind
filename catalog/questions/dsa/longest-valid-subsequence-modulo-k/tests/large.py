"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_values(rng):
    # Values anywhere in range and a random k, so the remainders scatter and no long run is easy to see.
    return {"nums": [rng.int(1, 10_000_000) for _ in range(N)], "k": rng.int(2, 1000)}


def alternating_pairs(rng):
    # Even positions share one remainder t and odd positions share the remainder that pairs with it, so every
    # neighboring pair sums to a multiple of 1000 and the whole row is one valid subsequence.
    t = rng.int(0, 999)
    nums = []
    for i in range(N):
        residue = t if i % 2 == 0 else (1000 - t) % 1000
        nums.append(1000 * rng.int(1, 9_999) + residue)
    return {"nums": nums, "k": 1000}


def descending_top(rng):
    # The largest values in descending order, with k = 999 so the remainders keep moving.
    return {"nums": [10_000_000 - i for i in range(N)], "k": 999}
