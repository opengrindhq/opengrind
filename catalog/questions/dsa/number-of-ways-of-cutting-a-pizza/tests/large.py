"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_50(rng):
    rows = ["".join("A" if rng.int(1, 100) <= 35 else "." for _ in range(N)) for _ in range(N)]
    return {"pizza": rows, "k": 10}


def all_apples(rng):
    return {"pizza": ["A" * N for _ in range(N)], "k": 10}


def sparse_50(rng):
    rows = ["".join("A" if rng.int(1, 100) <= 4 else "." for _ in range(N)) for _ in range(N)]
    return {"pizza": rows, "k": 7}
