# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def random_row(rng):
    return {'nums': [rng.int(1, 1000) for _ in range(1000)], 'p': rng.int(500, 1000)}


def ones_and_twos(rng):
    # 900 ones and 100 twos, shuffled, with the limit at its maximum.
    nums = [1] * 900 + [2] * 100
    rng.shuffle(nums)
    return {'nums': nums, 'p': 1000}


def small_values(rng):
    return {'nums': [rng.int(1, 3) for _ in range(1000)], 'p': 1000}
