"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

# Half the limit: a stored answer must stay under 200,000 characters once packed, and 100,000 does not fit.
N = 50_000


def random_pattern(rng):
    return {"s": "".join("I" if rng.int(0, 1) else "D" for _ in range(N))}


def all_increase(rng):
    return {"s": "I" * N}


def all_decrease(rng):
    return {"s": "D" * N}
