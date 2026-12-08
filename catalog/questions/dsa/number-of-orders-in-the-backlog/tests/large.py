"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_orders(rng):
    return {"orders": [[rng.int(1, 10**9), rng.int(1, 10**9), rng.int(0, 1)] for _ in range(N)]}


def narrow_prices(rng):
    # Only forty prices, so buys and sells keep meeting and the backlog stays small.
    return {"orders": [[rng.int(1, 40), rng.int(1, 10**9), rng.int(0, 1)] for _ in range(N)]}


def sells_then_buys(rng):
    # Huge sells come first and pile up in the backlog, so the total passes the modulus before the buys arrive.
    half = N // 2
    sells = [[rng.int(1, 10**9), 10**9, 1] for _ in range(half)]
    buys = [[rng.int(1, 10**9), rng.int(1, 10**9), 0] for _ in range(N - half)]
    return {"orders": sells + buys}
