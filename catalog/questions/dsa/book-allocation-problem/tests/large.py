"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10000


def random_pages(rng):
    return {"pages": [rng.int(1, 100000) for _ in range(N)], "students": rng.int(2, 100)}


def same_pages(rng):
    return {"pages": [100000] * N, "students": 3}


def many_students(rng):
    return {"pages": [rng.int(1, 100000) for _ in range(N)], "students": rng.int(2, 5000)}
