"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100


def random_long(rng):
    return {"nums": [rng.int(-100, 100) for _ in range(N)]}


def all_zero_long(rng):
    return {"nums": [0] * N}


def planted_triples_long(rng):
    # Each triple is outer, middle, outer with the middle twice the outer sum, so many runs count.
    nums = []
    while len(nums) + 3 <= N - 1:
        a = rng.int(-25, 25)
        c = rng.int(-25, 25)
        nums.extend([a, 2 * (a + c), c])
    nums.append(rng.int(-100, 100))
    return {"nums": nums}
