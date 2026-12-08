"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"
LIMIT = 10**9


def random_points(rng):
    # Coordinates anywhere in range, tags at random: the square fills up after a handful of points.
    points = [[rng.int(-LIMIT, LIMIT), rng.int(-LIMIT, LIMIT)] for _ in range(N)]
    return {"points": points, "s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def points_on_a_line(rng):
    # Points at distances 1 to N along one axis, tags cycling through the alphabet.
    points = [[i, 0] for i in range(1, N + 1)]
    return {"points": points, "s": "".join(LETTERS[i % 26] for i in range(N))}


def one_big_ring(rng):
    # Every point is on the same square boundary, at the largest distance, with distinct heights.
    heights = rng.sample(range(-LIMIT, LIMIT + 1), N)
    points = [[LIMIT, y] for y in heights]
    return {"points": points, "s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}
