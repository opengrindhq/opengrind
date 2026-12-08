"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_values(rng):
    return {"nums": [rng.int(2, 1000) for _ in range(N)]}


def all_997(rng):
    return {"nums": [997] * N}


def sweep_values(rng):
    # Every value from 2 to 1,000 in turn, so the list holds both 49 and 961 (squares of primes).
    return {"nums": [(i % 999) + 2 for i in range(N)]}
