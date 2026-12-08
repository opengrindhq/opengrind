"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_max(rng):
    # The full list of 100,000 values, and 300 multipliers, all drawn from the value range.
    return {
        "nums": [rng.int(-1000, 1000) for _ in range(100000)],
        "multipliers": [rng.int(-1000, 1000) for _ in range(300)],
    }


def all_max(rng):
    # Every value and every multiplier at the top of the range.
    return {"nums": [1000] * 100000, "multipliers": [1000] * 300}


def tight(rng):
    # Equal lengths: every value in nums is used, so the front and back choices meet in the middle.
    return {
        "nums": [rng.int(-1000, 1000) for _ in range(300)],
        "multipliers": [rng.int(-1000, 1000) for _ in range(300)],
    }
