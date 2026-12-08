"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30_000


def random_prices(rng):
    return {"prices": [rng.int(0, 10_000) for _ in range(N)]}


def zigzag_prices(rng):
    # Swings between the two limits on every day: many trades, each worth the full range.
    return {"prices": [0 if i % 2 == 0 else 10_000 for i in range(N)]}


def rising_prices(rng):
    # Climbs steadily across the whole range, so one long climb holds the whole answer.
    return {"prices": [i * 10_000 // (N - 1) for i in range(N)]}
