"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def long_random(rng):
    # Full-length number with random bits; the leading 1 keeps it a proper binary numeral.
    bits = ["1"] + [str(rng.int(0, 1)) for _ in range(799)]
    return {"s": "".join(bits), "k": rng.int(1, 5)}


def long_ones(rng):
    # The largest number the input allows, with the largest step budget.
    return {"s": "1" * 800, "k": 5}


def long_lead(rng):
    # One 1 bit followed by 799 zeros: a single very large power of two.
    return {"s": "1" + "0" * 799, "k": 5}
