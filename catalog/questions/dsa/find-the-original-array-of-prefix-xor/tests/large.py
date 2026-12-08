"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_prefix(rng):
    return {"pref": [rng.int(0, 1_000_000) for _ in range(N)]}


def limit_prefix(rng):
    return {"pref": [1_000_000] * N}


def rising_prefix(rng):
    return {"pref": sorted(rng.sample(range(0, 1_000_001), N))}
