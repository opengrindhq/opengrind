"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _word(rng, n):
    return "".join([chr(97 + rng.int(0, 25)) for _ in range(n)])


def identical_long(rng):
    s = _word(rng, 100)
    return {"s1": s, "s2": s, "s3": s}


def random_prefix(rng):
    # The three strings share a random start, then their next letters differ.
    shared = _word(rng, rng.int(1, 50))
    s1 = shared + "a" + _word(rng, rng.int(0, 99 - len(shared)))
    s2 = shared + "b" + _word(rng, rng.int(0, 99 - len(shared)))
    s3 = shared + "c" + _word(rng, rng.int(0, 99 - len(shared)))
    return {"s1": s1, "s2": s2, "s3": s3}


def no_match_long(rng):
    # Each string starts with a different letter, so they can never agree.
    return {"s1": "a" + _word(rng, 99), "s2": "b" + _word(rng, 99), "s3": "c" + _word(rng, 99)}
