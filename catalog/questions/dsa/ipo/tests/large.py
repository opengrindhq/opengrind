"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_capital(rng):
    # 100,000 projects. Most need little cash, and a few need up to a billion.
    n = 100_000
    profits = [rng.int(0, 10_000) for _ in range(n)]
    capital = [rng.int(0, 5_000) if rng.int(0, 9) else rng.int(0, 1_000_000_000) for _ in range(n)]
    return {"k": 100_000, "w": rng.int(0, 1_000), "profits": profits, "capital": capital}


def high_cash(rng):
    # Starting cash of a billion, so almost every project is affordable from the start.
    n = 100_000
    profits = [rng.int(0, 10_000) for _ in range(n)]
    capital = [rng.int(0, 1_000_000_000) for _ in range(n)]
    return {"k": 100_000, "w": 1_000_000_000, "profits": profits, "capital": capital}


def unlock_chain(rng):
    # Project i needs exactly i cash, so each finished project unlocks the next one.
    n = 100_000
    profits = [rng.int(0, 10_000) for _ in range(n)]
    capital = list(range(n))
    return {"k": 100_000, "w": 0, "profits": profits, "capital": capital}
