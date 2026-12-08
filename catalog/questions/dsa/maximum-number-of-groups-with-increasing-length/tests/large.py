"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_limits(rng):
    # 100,000 limits of up to 5,000 each: the total usage is large enough for many groups.
    return {"usage_limits": [rng.int(1, 5000) for _ in range(100000)]}


def equal_limits(rng):
    # Every number may be used a billion times, so the group count is capped by the number of numbers.
    return {"usage_limits": [10**9] * 100000}


def skew_limits(rng):
    # One huge limit among many tiny ones.
    return {"usage_limits": [10**9] + [rng.int(1, 5) for _ in range(99999)]}
