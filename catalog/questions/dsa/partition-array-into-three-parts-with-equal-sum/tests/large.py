"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def zero_sum_pairs(rng):
    # Random values, each followed by its negative: the whole array sums to 0, so the cuts land on 0.
    arr = []
    for _ in range(N // 2):
        v = rng.int(-10_000, 10_000)
        arr.append(v)
        arr.append(-v)
    return {"arr": arr}


def not_divisible(rng):
    # Random values whose total is not a multiple of 3, so no three equal parts can exist.
    arr = [rng.int(-10_000, 10_000) for _ in range(N)]
    if sum(arr) % 3 == 0:
        arr[0] = arr[0] - 1 if arr[0] > -10_000 else arr[0] + 1
    return {"arr": arr}
