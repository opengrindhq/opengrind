"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N)), "k": 200}


def two_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 1)) for _ in range(N)), "k": 1}


def a_and_z(rng):
    return {"s": "".join("az"[rng.int(0, 1)] for _ in range(N)), "k": 7}
