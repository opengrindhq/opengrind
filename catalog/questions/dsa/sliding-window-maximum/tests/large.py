"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_stream(rng):
    # Random heights with a wide window: a fresh scan of the window for every position is far too slow.
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "k": 50_000}


def rising_ramp(rng):
    # Values climb steadily, so the answer keeps moving to the newest value and no shortcut skips the scan.
    return {"nums": [i * 20_000 // N - 10_000 for i in range(N)], "k": 50_000}


def flat_top(rng):
    # Every value is at the limit and the window is the whole array: one answer, the largest value.
    return {"nums": [10_000] * N, "k": N}


def unit_stream(rng):
    # A window of one value: the answer is the array itself.
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "k": 1}
