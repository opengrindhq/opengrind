"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 50


def random_prices(rng):
    return {"prices": [rng.int(1, 100) for _ in range(N)], "money": rng.int(1, 100)}


def all_costly(rng):
    return {"prices": [100] * N, "money": 100}


def shuffled_small(rng):
    prices = list(range(1, N + 1))
    rng.shuffle(prices)
    return {"prices": prices, "money": 100}
