"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    # Values spread over the whole range, with the smallest and largest possible values included.
    nums = [rng.int(1, 1_000_000_000) for _ in range(N)]
    nums[0] = 1
    nums[1] = 1_000_000_000
    return {"nums": nums}


def shuffled_run(rng):
    # The values 1 to 100,000 in a random order, with 500 entries overwritten by random values, so repeats
    # and gaps both appear.
    nums = list(range(1, N + 1))
    rng.shuffle(nums)
    for _ in range(500):
        nums[rng.int(0, N - 1)] = rng.int(1, N)
    return {"nums": nums}


def clustered(rng):
    # Values drawn from a range of only 150,000, so many repeat and the best run sits in a dense patch.
    return {"nums": [rng.int(1, 150_000) for _ in range(N)]}
