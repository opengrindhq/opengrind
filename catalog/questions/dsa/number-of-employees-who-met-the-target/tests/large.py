"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 50


def random_fifty(rng):
    return {"hours": [rng.int(0, 100_000) for _ in range(N)], "target": rng.int(0, 100_000)}


def all_top(rng):
    return {"hours": [100_000] * N, "target": 100_000}
