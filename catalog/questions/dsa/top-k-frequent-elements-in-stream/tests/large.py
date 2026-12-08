# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_stream(rng):
    # Small value range, so many repeats and many close counts.
    return {"nums": [rng.int(-50, 50) for _ in range(N)], "k": 10}


def full_stream(rng):
    # Every number at the top limit: one value, always leading.
    return {"nums": [1_000_000_000] * N, "k": 10}


def distinct_stream(rng):
    # Every number different, in shuffled order, spread across the range.
    nums = [i * 3 - 150_000 for i in range(N)]
    rng.shuffle(nums)
    return {"nums": nums, "k": 5}
