"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(0, 10_000) for _ in range(N)]}


def rising_row(rng):
    # Sums keep growing, so many cut pairs are close to valid and no shortcut skips the scan.
    return {"nums": [i * 10_000 // N for i in range(N)]}


def full_row(rng):
    # Every value at the limit: every equal-sized piece counts, and the answer needs the modulus.
    return {"nums": [10_000] * N}


def zero_row(rng):
    # Every pair of cuts is good, and there are more of them than the modulus.
    return {"nums": [0] * N}
