"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100000
LIMIT = 100000
K_MAX = 20000000000


def random_lists(rng):
    arr = [rng.int(-LIMIT, LIMIT) for _ in range(N)]
    brr = [rng.int(-LIMIT, LIMIT) for _ in range(N)]
    return {"arr": arr, "brr": brr, "k": rng.int(0, K_MAX)}


def full_swing(rng):
    # Every value of arr must move the whole range, so the in-place cost is at its largest.
    return {"arr": [LIMIT] * N, "brr": [-LIMIT] * N, "k": K_MAX}


def shuffled_pairs(rng):
    # brr holds the same values as arr in another order, so one rearrangement is all that is needed.
    arr = [rng.int(-LIMIT, LIMIT) for _ in range(N)]
    brr = list(arr)
    rng.shuffle(brr)
    return {"arr": arr, "brr": brr, "k": rng.int(0, 1000)}
