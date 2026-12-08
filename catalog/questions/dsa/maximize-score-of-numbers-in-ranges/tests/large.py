"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100000


def random_ranges(rng):
    return {"start": [rng.int(0, 10**9) for _ in range(N)], "d": rng.int(0, 10**9)}


def same_start(rng):
    return {"start": [10**9] * N, "d": 10**9}


def even_ladder(rng):
    # Ranges that step up by 10000 and are 9999 wide: they never overlap, so the answer is the step.
    return {"start": [i * 10000 for i in range(N)], "d": 9999}
