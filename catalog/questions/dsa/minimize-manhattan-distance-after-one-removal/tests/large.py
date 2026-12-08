"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
M = 100_000_000


def random_points(rng):
    return {"points": [[rng.int(1, M), rng.int(1, M)] for _ in range(N)]}


def diagonal_points(rng):
    # Every point sits on the diagonal, spaced 1,000 apart, so the spread is wide in both coordinates.
    return {"points": [[i * 1000 + 1, i * 1000 + 1] for i in range(N)]}


def same_point(rng):
    # Every point is the same, so removing any one of them leaves a largest distance of 0.
    return {"points": [[M, 1] for _ in range(N)]}
