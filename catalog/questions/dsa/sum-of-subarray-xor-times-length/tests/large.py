"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 5000


def random_row(rng):
    return {"nums": [rng.int(0, 1000) for _ in range(N)]}


def full_row(rng):
    # Every value at the limit.
    return {"nums": [1000] * N}


def rising_row(rng):
    # Values rise slowly, each repeated five times, so no shortcut skips the scan.
    return {"nums": [i * 1000 // N for i in range(N)]}
