"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_large(rng):
    return {"nums": [rng.int(0, 100_000_000) for _ in range(N)]}


def all_top(rng):
    return {"nums": [100_000_000] * N}


def powers_cycle(rng):
    # 2^26 is the largest power of two at most 10^8, so bits 0 to 26 are all in play.
    return {"nums": [1 << (i % 27) for i in range(N)]}
