"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LENGTH = 50  # the longest word allowed


def random_word(rng):
    return {"word": "".join("abc"[rng.int(0, 2)] for _ in range(LENGTH))}


def backwards_word(rng):
    # The letters go c, b, a, c, b, a, ... so almost every step has to go around the cycle.
    pattern = "cba" * (LENGTH // 3 + 1)
    return {"word": pattern[:LENGTH]}
