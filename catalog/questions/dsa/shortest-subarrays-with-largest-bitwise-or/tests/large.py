"""Generators for the generated tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000


def small_random(rng):
    return {"nums": [rng.int(0, 7) for _ in range(rng.int(1, 8))]}


def long_random(rng):
    # Full-range values: the running OR fills up within a few steps, so the scan stays short.
    return {"nums": [rng.int(0, 10**9) for _ in range(N)]}


def long_bit_cycle(rng):
    # One bit per element, at the top of the range: the largest OR needs thirty different elements.
    return {"nums": [1 << rng.int(0, 29) for _ in range(N)]}


def long_sparse(rng):
    # Almost all zeros, with a few set values near the end: each start has to scan almost to the end.
    nums = [0] * N
    nums[N - 1] = 10**9
    for _ in range(3):
        nums[rng.int(N // 2, N - 2)] = rng.int(1, 10**9)
    return {"nums": nums}
