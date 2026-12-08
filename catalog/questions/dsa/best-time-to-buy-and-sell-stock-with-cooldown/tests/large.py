"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 5_000


def random_prices(rng):
    return {"prices": [rng.int(0, 1_000) for _ in range(N)]}


def zigzag_prices(rng):
    # Low days and high days alternate, so a sale is almost always worth making but blocks the next buy.
    return {"prices": [1_000 if i % 2 else rng.int(0, 10) for i in range(N)]}


def ramp_prices(rng):
    # The trend climbs from 0 to the top of the range, with small random dips along the way.
    return {"prices": [min(1_000, i // 5 + rng.int(0, 3)) for i in range(N)]}
