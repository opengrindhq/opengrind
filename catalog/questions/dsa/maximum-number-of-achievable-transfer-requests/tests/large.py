"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pairs(rng):
    # The largest building count and the largest request count the statement allows.
    return {"n": 20, "requests": [[rng.int(0, 19), rng.int(0, 19)] for _ in range(16)]}


def cycle_pairs(rng):
    # Four buildings in a loop, each step repeated: every request can be granted together.
    return {"n": 20, "requests": [[i % 4, (i % 4 + 1) % 4] for i in range(16)]}


def chain_pairs(rng):
    # Sixteen steps along a line of buildings: nothing ever returns, so only the empty set balances.
    return {"n": 20, "requests": [[i, i + 1] for i in range(16)]}
