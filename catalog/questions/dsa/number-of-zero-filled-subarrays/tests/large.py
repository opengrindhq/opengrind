"""Generators for large tests."""

N = 100_000


def large_all_zeros(rng):
    return {"nums": [0] * N}


def large_sporadic_zeros(rng):
    return {"nums": [0 if rng.int(0, 3) == 0 else rng.int(1, 1000) for _ in range(N)]}


def large_blocks(rng):
    nums = []
    while len(nums) < N:
        zero_len = rng.int(1, 50)
        nums.extend([0] * min(zero_len, N - len(nums)))
        if len(nums) < N:
            nums.append(rng.int(1, 1000))
    return {"nums": nums}
