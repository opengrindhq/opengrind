"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LENGTH = 7


def seven_mixed(rng):
    # Seven tiles drawn from only four letters, so most rows repeat.
    return {"tiles": "".join(chr(65 + rng.int(0, 3)) for _ in range(LENGTH))}


def seven_random(rng):
    # Seven tiles from the whole alphabet.
    return {"tiles": "".join(chr(65 + rng.int(0, 25)) for _ in range(LENGTH))}
