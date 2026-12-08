"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000
TOP = 100_000


def random_prices(rng):
    return {"prices": [rng.int(0, TOP) for _ in range(N)]}


def zigzag_prices(rng):
    # Prices climb for a thousand days, then fall for a thousand, and repeat, clamped to the limits. Several trades pay.
    prices = []
    level = TOP // 2
    for i in range(N):
        step = rng.int(1, 2000)
        level = max(0, min(TOP, level + (step if (i // 1000) % 2 == 0 else -step)))
        prices.append(level)
    return {"prices": prices}


def rising_prices(rng):
    # A steady climb from the bottom to the top: one trade is best and a second trade adds nothing.
    return {"prices": [i * TOP // (N - 1) for i in range(N)]}
