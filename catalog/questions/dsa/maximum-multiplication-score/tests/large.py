"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_pair(rng):
    return {
        "a": [rng.int(-100_000, 100_000) for _ in range(4)],
        "b": [rng.int(-100_000, 100_000) for _ in range(N)],
    }


def limit_pair(rng):
    return {"a": [100_000] * 4, "b": [100_000] * N}


def flip_pair(rng):
    return {
        "a": [-100_000, 100_000, -100_000, 100_000],
        "b": [rng.int(-100_000, 100_000) for _ in range(N)],
    }
