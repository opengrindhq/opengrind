"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def large_all_max(rng):
    return {"nums": [100_000] * 100_000}


def large_random(rng):
    return {"nums": [rng.int(0, 100_000) for _ in range(100_000)]}


def large_last_optimal(rng):
    # Place a large value initially followed by mostly 0s, making the last index optimal
    vals = [100_000] + [0] * 99_999
    return {"nums": vals}
