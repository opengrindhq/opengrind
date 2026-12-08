"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"arr": [rng.int(-100_000, 100_000) for _ in range(N)], "k": rng.int(1, N)}


def rising_values(rng):
    # Every other whole number from the bottom of the range to the top: the strongest values sit at both ends.
    return {"arr": [-100_000 + 2 * i for i in range(N)], "k": 2_500}


def all_top_values(rng):
    # Every value at the limit: distances tie everywhere, so the bigger values win.
    return {"arr": [100_000] * N, "k": 77_777}
