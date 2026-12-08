"""Generators for the tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns the arguments
by name. Expected outputs are computed by the build, never written here. The picks are random, so the checker
looks at the shares of each index, which needs enough picks to be meaningful."""


def _run(weights, picks):
    return {"calls": ["Solution"] + ["pick_index"] * picks, "inputs": [[weights]] + [[] for _ in range(picks)]}


def wide_pair(rng):
    return _run([1, 9], 2_000)


def sorted_trap(rng):
    return _run([5, 1, 9], 3_000)


def increasing_run(rng):
    return _run([1, 2, 3, 4, 5, 6, 7, 8], 2_000)


def decreasing_run(rng):
    return _run([8, 7, 6, 5, 4, 3, 2, 1], 2_000)


def all_equal_run(rng):
    return _run([5, 5, 5, 5], 2_000)


def typical_run(rng):
    return _run([3, 1, 4, 1, 5, 9, 2, 6], 2_000)


def unsorted_run(rng):
    return _run([4, 9, 2, 7, 1], 2_000)


def duplicates_run(rng):
    return _run([7, 7, 2, 2], 2_000)


def value_limit_run(rng):
    return _run([100_000, 1], 2_000)


def max_weights(rng):
    return _run([rng.int(1, 100_000) for _ in range(10_000)], 10_000)


def max_skew(rng):
    # The heavy weight comes last, so a scan walks the whole list on most picks.
    return _run([1] * 9_999 + [100_000], 10_000)
