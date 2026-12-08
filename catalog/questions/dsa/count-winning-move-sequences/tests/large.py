"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def long_random(rng):
    # A thousand random moves: the counts pass the modulus many times over.
    return {"s": "".join("FWE"[rng.int(0, 2)] for _ in range(1000))}


def long_cycle(rng):
    # The three moves in a repeating cycle, cut to the full length.
    return {"s": ("FWE" * 334)[:1000]}


def long_all_w(rng):
    # The same move every round: the most one-sided input at the full length.
    return {"s": "W" * 1000}
