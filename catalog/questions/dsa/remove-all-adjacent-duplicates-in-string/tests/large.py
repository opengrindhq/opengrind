"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def nested_mirror(rng):
    # A run of letters that never repeats next to itself, then its mirror image: every cancel exposes the next.
    half = "".join(chr(97 + i % 26) for i in range(50000))
    return {"s": half + half[::-1]}


def two_letters(rng):
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(100000))}


def alternating_pairs(rng):
    return {"s": "ab" * 50000}
