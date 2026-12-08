N = 100_000


def random_row(rng):
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)], "k": rng.int(1, 100_000)}


def rising_row(rng):
    return {"nums": [i * 10_000 for i in range(N)], "k": rng.int(1, 100_000)}


def peak_row(rng):
    nums = [1_000_000_000] * N
    nums[N // 2] = 0
    return {"nums": nums, "k": 100_000}
