"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here. Every input keeps each answer within 32 bits."""

N = 100_000


def random_signs(rng):
    # Only 1 and -1, so every product is 1 or -1.
    return {"nums": [1 if rng.int(0, 1) else -1 for _ in range(N)]}


def one_zero(rng):
    # One zero: its own answer is the product of the rest, and every other answer is 0.
    nums = [1 if rng.int(0, 1) else -1 for _ in range(N)]
    nums[rng.int(0, N - 1)] = 0
    return {"nums": nums}


def few_twos(rng):
    # Ones, with four 2s: no answer can exceed 16.
    nums = [1] * N
    for _ in range(4):
        nums[rng.int(0, N - 1)] = 2
    return {"nums": nums}


def all_ones(rng):
    return {"nums": [1] * N}
