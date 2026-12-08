"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_short(rng):
    # Between 20 and 60 letters, so it never repeats the fixed tests above.
    length = rng.int(20, 60)
    return {"word": "".join(chr(97 + rng.int(0, 9)) for _ in range(length))}


def random_max(rng):
    return {"word": "".join(chr(97 + rng.int(0, 9)) for _ in range(100000))}


def all_a(rng):
    return {"word": "a" * 100000}


def pattern(rng):
    return {"word": "abcdefghij" * 10000}
