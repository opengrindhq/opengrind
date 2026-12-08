"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

CALLS = 100000


def _stream(value, k, nums):
    return {"calls": ["DataStream"] + ["consec"] * len(nums), "inputs": [[value, k]] + [[x] for x in nums]}


def long_run_with_one_break(rng):
    # One 1 somewhere among 100,000 copies of the target. With k = 50,000, the answer is true only while
    # the last 50,000 numbers are all the target, so the break turns it false until 50,000 calls have passed.
    value = 1000000000
    p = rng.int(0, CALLS - 1)
    nums = [1 if i == p else value for i in range(CALLS)]
    return _stream(value, 50000, nums)


def two_values(rng):
    # Only 1s and 2s, target 1, k = 2: runs of 1 keep ending and starting again.
    nums = [rng.int(1, 2) for _ in range(CALLS)]
    return _stream(1, 2, nums)


def random_values(rng):
    # Values spread over the whole range; the target shows up about one time in four.
    value = 500000000
    nums = [value if rng.int(1, 4) == 1 else rng.int(1, 1000000000) for _ in range(CALLS)]
    return _stream(value, 3, nums)
