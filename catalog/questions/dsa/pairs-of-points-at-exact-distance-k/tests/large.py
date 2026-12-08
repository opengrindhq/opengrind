"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 50_000


def random_points(rng):
    # Points packed into a small square, so many pairs sit at every distance up to 100.
    coordinates = [[rng.int(0, 300), rng.int(0, 300)] for _ in range(N)]
    return {"coordinates": coordinates, "k": rng.int(0, 100)}


def far_points(rng):
    # Points near the top of the range: the XOR parts stay small, so distance 100 is common.
    coordinates = [[rng.int(999_900, 1_000_000), rng.int(999_900, 1_000_000)] for _ in range(N)]
    return {"coordinates": coordinates, "k": 100}


def spread_points(rng):
    # Points all over the allowed square: almost no pairs sit at distance 0.
    coordinates = [[rng.int(0, 1_000_000), rng.int(0, 1_000_000)] for _ in range(N)]
    return {"coordinates": coordinates, "k": 0}


def same_point(rng):
    # Every point on one spot: every pair is at distance 0.
    return {"coordinates": [[7, 9] for _ in range(N)], "k": 0}
