"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100


def random_points(rng):
    # 100 points anywhere on the grid, negative and positive coordinates alike.
    return {"points": [[rng.int(-1000, 1000), rng.int(-1000, 1000)] for _ in range(N)]}


def alternating_corners(rng):
    # The two opposite corners, in turn. Every leg crosses the whole grid.
    return {"points": [[-1000, -1000] if i % 2 == 0 else [1000, 1000] for i in range(N)]}


def small_grid(rng):
    # 100 points in a 7 by 7 block around the origin, so many points repeat.
    return {"points": [[rng.int(-3, 3), rng.int(-3, 3)] for _ in range(N)]}
