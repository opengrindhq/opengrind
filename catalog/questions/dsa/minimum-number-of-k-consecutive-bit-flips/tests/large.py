"""Generators for large tests."""

N = 100_000


def large_dense_flips(rng):
    k = 20_000
    flip_starts = [rng.int(0, 1) for _ in range(N - k + 1)]
    diff = [0] * (N + 1)
    for i, f in enumerate(flip_starts):
        if f:
            diff[i] ^= 1
            diff[i + k] ^= 1
    cur = 0
    nums = [0] * N
    for i in range(N):
        cur ^= diff[i]
        nums[i] = 1 ^ cur
    return {"nums": nums, "k": k}


def large_no_answer(rng):
    k = 20_000
    flip_starts = [rng.int(0, 1) for _ in range(N - k + 1)]
    diff = [0] * (N + 1)
    for i, f in enumerate(flip_starts):
        if f:
            diff[i] ^= 1
            diff[i + k] ^= 1
    cur = 0
    nums = [0] * N
    for i in range(N):
        cur ^= diff[i]
        nums[i] = 1 ^ cur
    nums[N - 1] ^= 1
    return {"nums": nums, "k": k}


def large_random(rng):
    k = 10_000
    nums = [rng.int(0, 1) for _ in range(N)]
    return {"nums": nums, "k": k}
