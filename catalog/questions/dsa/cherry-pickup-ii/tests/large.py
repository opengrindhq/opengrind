"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 70


def large_random(rng):
    return {"grid": [[rng.int(0, 100) for _ in range(N)] for _ in range(N)]}


def large_full(rng):
    # Every cell holds the most cherries allowed, so every cell a robot passes pays.
    return {"grid": [[100] * N for _ in range(N)]}


def large_sparse(rng):
    # Most cells are empty. About one cell in ten holds 90 to 100 cherries, so the walks have to find them.
    return {"grid": [[rng.int(90, 100) if rng.int(0, 9) == 0 else 0 for _ in range(N)] for _ in range(N)]}
