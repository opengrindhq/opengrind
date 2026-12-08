# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100000


def random_values(rng):
    # Distinct values: each block of ten holds one number, so nothing repeats.
    nums = [i * 10 + rng.int(0, 9) for i in range(1, N + 1)]
    rng.shuffle(nums)
    return {"nums": nums}


def limit_values(rng):
    # Numbers close to the upper limit, all different.
    return {"nums": [1_000_000_000 - 9 * i for i in range(N)]}


def ascending_values(rng):
    return {"nums": list(range(1, N + 1))}
