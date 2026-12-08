"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 2000


def random_values(rng):
    # Values from 0 to 1000, so equal neighbours and zeros both turn up.
    return {"nums": [rng.int(0, 1000) for _ in range(N)]}


def small_values(rng):
    # Only 0, 1 and 2: long runs of equal neighbours and many merges.
    return {"nums": [rng.int(0, 2) for _ in range(N)]}


def max_equal(rng):
    # Every value at the limit: each pair merges once, leaving 1000 values of 2000 and 1000 zeros.
    return {"nums": [1000] * N}
