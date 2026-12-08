"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_letters(rng):
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(100000))
    return {"s": s, "repeat_limit": rng.int(1, 4000)}


def z_then_a(rng):
    # The two letters are far apart in the alphabet and both very frequent, so every break matters.
    return {"s": "z" * 50000 + "a" * 50000, "repeat_limit": 1}


def no_limit(rng):
    s = "".join(chr(97 + rng.int(0, 25)) for _ in range(100000))
    return {"s": s, "repeat_limit": 100000}
