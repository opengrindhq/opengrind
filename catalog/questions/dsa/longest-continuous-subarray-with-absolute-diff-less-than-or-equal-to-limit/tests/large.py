"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
TOP = 1_000_000_000


def random_values(rng):
    # Values are spread over the whole range; a limit of about a third of it keeps runs short but not tiny.
    return {"nums": [rng.int(1, TOP) for _ in range(N)], "limit": rng.int(300_000_000, 340_000_000)}


def slow_rise(rng):
    # A slow climb from 1 to just under 10^9: a run can cover about half the array, so no shortcut skips the scan.
    return {"nums": [1 + i * 10_000 for i in range(N)], "limit": 500_000_000}


def all_large_equal(rng):
    # Every value at the top of the range with a limit of 0: the whole array is one run.
    return {"nums": [TOP] * N, "limit": 0}
