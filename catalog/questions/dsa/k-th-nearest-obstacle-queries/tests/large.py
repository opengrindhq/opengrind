"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000
LIMIT = 1_000_000_000


def random_points(rng):
    # Distinct x values make every point unique; y is free within the limits.
    xs = rng.sample(range(-LIMIT, LIMIT + 1), N)
    return {"queries": [[x, rng.int(-LIMIT, LIMIT)] for x in xs], "k": rng.int(1, 100_000)}


def rising_line(rng):
    # Obstacles march away from the origin one step at a time, so the k-th nearest keeps moving outward.
    return {"queries": [[i, 0] for i in range(1, N + 1)], "k": 100_000}


def equal_line(rng):
    # Every obstacle is the same distance from the origin, at the largest coordinates allowed.
    return {"queries": [[i, LIMIT - i] for i in range(N)], "k": 77_777}
