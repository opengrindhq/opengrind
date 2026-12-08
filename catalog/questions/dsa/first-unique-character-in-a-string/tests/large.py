"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_text(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def pairs_then_single(rng):
    # Every letter repeats until the last character, which is the only unique one.
    return {"s": "ab" * 49_999 + "c"}


def repeat_then_single(rng):
    return {"s": "z" * 99_999 + "y"}
