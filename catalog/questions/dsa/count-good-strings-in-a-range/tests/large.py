"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def full_span(rng):
    # The whole range of 500-letter strings, avoiding a 30-letter piece: the count runs far past the modulus.
    evil = "".join("abc"[rng.int(0, 2)] for _ in range(30))
    return {"n": 500, "s1": "a" * 500, "s2": "z" * 500, "evil": evil}


def random_span(rng):
    n = 500
    a = "".join(chr(97 + rng.int(0, 25)) for _ in range(n))
    b = "".join(chr(97 + rng.int(0, 25)) for _ in range(n))
    low, high = sorted([a, b])
    evil = "".join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(1, 50)))
    return {"n": n, "s1": low, "s2": high, "evil": evil}


def shared_prefix(rng):
    # Both bounds share a long prefix, so the two walks stay tight for most of the string.
    prefix = "".join(chr(97 + rng.int(0, 24)) for _ in range(450))
    evil = "".join("xyz"[rng.int(0, 2)] for _ in range(6))
    return {"n": 500, "s1": prefix + "a" * 50, "s2": prefix + "z" * 50, "evil": evil}
