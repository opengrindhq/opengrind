"""Generators for the large and medium tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""


def short_exam(rng):
    return {"questions": [[rng.int(1, 20), rng.int(1, 4)] for _ in range(12)]}


def random_exam(rng):
    return {"questions": [[rng.int(1, 100000), rng.int(1, 100000)] for _ in range(100000)]}


def light_brain(rng):
    return {"questions": [[rng.int(1, 100000), 1] for _ in range(100000)]}


def all_max(rng):
    return {"questions": [[100000, 100000] for _ in range(100000)]}
