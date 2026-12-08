"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def nines_large(rng):
    # The longest list, every digit at the top of its range.
    return {"nums": [9] * 1000}


def random_large(rng):
    # The longest list, digits picked at random from 0 to 9.
    return {"nums": [rng.int(0, 9) for _ in range(1000)]}


def sparse_large(rng):
    # The longest list, almost all zeros, with 40 digits set to a random value from 1 to 9.
    nums = [0] * 1000
    for i in rng.sample(list(range(1000)), 40):
        nums[i] = rng.int(1, 9)
    return {"nums": nums}
