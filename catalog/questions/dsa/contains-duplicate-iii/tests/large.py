"""Generators for the random and large tests. Each takes the harness's seeded `rng` and returns the arguments
by name. Expected outputs are computed by the build, never written here."""


def random_small(rng):
    n = rng.int(2, 12)
    return {
        "nums": [rng.int(-5, 5) for _ in range(n)],
        "index_diff": rng.int(1, n),
        "value_diff": rng.int(0, 3),
    }


def random_medium(rng):
    n = rng.int(500, 1500)
    return {
        "nums": [rng.int(-1000, 1000) for _ in range(n)],
        "index_diff": rng.int(1, n),
        "value_diff": rng.int(0, 20),
    }


def distinct_far(rng):
    # Every value is different and value_diff is 0, so no two values are equal: the answer is false.
    return {
        "nums": rng.sample(range(-10**9, 10**9 + 1), 100000),
        "index_diff": 100000,
        "value_diff": 0,
    }


def planted_far(rng):
    # Distinct values, then the last value is made equal to the first: the only equal pair is at the two ends.
    nums = rng.sample(range(-10**9, 10**9 + 1), 100000)
    nums[-1] = nums[0]
    return {"nums": nums, "index_diff": 100000, "value_diff": 0}


def big_window(rng):
    return {
        "nums": [rng.int(-10**9, 10**9) for _ in range(100000)],
        "index_diff": 50000,
        "value_diff": 10**9,
    }
