"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_large(rng):
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)], "k": 30_000}


def rising_large(rng):
    # Strictly rising values. Each slot's first candidate is the next value, so the scan stays wide for every slot.
    return {"nums": [i * 9_999 for i in range(N)], "k": 50_000}


def small_range_large(rng):
    # Only four distinct values, so ties are everywhere and the window scan must keep the right copy.
    return {"nums": [rng.int(0, 3) for _ in range(N)], "k": 50_000}
