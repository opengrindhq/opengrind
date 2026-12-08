"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence by name. Expected outputs are computed by the build, never written here."""


def _quotes(prices):
    return {"calls": ["StockSpanner"] + ["next"] * len(prices), "inputs": [[]] + [[p] for p in prices]}


def random_small(rng):
    return _quotes([rng.int(1, 20) for _ in range(30)])


def random_big(rng):
    return _quotes([rng.int(1, 100000) for _ in range(10000)])


def rising_big(rng):
    # Every price is higher than the last, so each call looks back over the whole history.
    return _quotes([10 * i for i in range(1, 10001)])


def equal_big(rng):
    # Every price is the top price, and equal prices count, so each call also looks back over everything.
    return _quotes([100000] * 10000)
