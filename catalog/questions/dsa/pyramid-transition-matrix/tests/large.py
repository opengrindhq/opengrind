"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "ABCDEF"
ALL = [x + y + z for x in LETTERS for y in LETTERS for z in LETTERS]


def random_sample(rng):
    bottom = "".join(LETTERS[rng.int(0, 5)] for _ in range(6))
    return {"bottom": bottom, "allowed": rng.sample(ALL, 120)}


def sparse_sample(rng):
    bottom = "".join(LETTERS[rng.int(0, 5)] for _ in range(6))
    return {"bottom": bottom, "allowed": rng.sample(ALL, 30)}


def all_allowed(rng):
    return {"bottom": "ABCDEF", "allowed": list(ALL)}
