"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_wide(rng):
    # Any target up to the limit, any draw size up to the limit.
    n = rng.int(0, 10_000)
    return {"n": n, "k": rng.int(0, n), "max_pts": rng.int(1, 10_000)}


def random_tight(rng):
    # Large targets close to n, so the window is busy for most of the run.
    n = rng.int(5_000, 10_000)
    return {"n": n, "k": rng.int(n - 4_000, n), "max_pts": rng.int(1, 10_000)}
