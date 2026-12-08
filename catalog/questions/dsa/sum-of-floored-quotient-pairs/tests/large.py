"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
MAX_VALUE = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, MAX_VALUE) for _ in range(N)]}


def all_max(rng):
    # Every pair gives 1, so the total is N squared, which is past the 32-bit range before the modulus.
    return {"nums": [MAX_VALUE] * N}


def small_values(rng):
    # Few distinct values, each repeated many times.
    return {"nums": [rng.int(1, 50) for _ in range(N)]}
