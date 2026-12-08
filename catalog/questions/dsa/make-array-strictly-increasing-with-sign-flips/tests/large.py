# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def random_row(rng):
    return {"a": [rng.int(1, 10000) for _ in range(100000)]}


def descending_row(rng):
    # Values fall slowly from the limit, so no index can rise above the one before it for long.
    return {"a": [10000 - i // 10 for i in range(100000)]}


def ones_row(rng):
    # Every step is 1: the values can't rise strictly past three choices, so the answer is -1.
    return {"a": [1] * 100000}


def full_ramp_row(rng):
    # Longest solvable input: -10000..-1, then 0, then 1..10000. The answer is n - 1.
    return {"a": list(range(10000, 0, -1)) + [1] + list(range(1, 10001))}
