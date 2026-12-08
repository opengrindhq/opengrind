"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_prices(rng):
    return {"prices": [rng.int(1, 49_999) for _ in range(N)], "fee": rng.int(0, 49_999)}


def zigzag_prices(rng):
    # Prices swing between the limits, so almost every day is a trade worth making.
    return {"prices": [1 if i % 2 == 0 else 49_999 for i in range(N)], "fee": 0}


def rising_prices(rng):
    # Prices climb from 1 to 49,999 in even steps.
    return {"prices": [1 + i * 49_998 // (N - 1) for i in range(N)], "fee": 1}
