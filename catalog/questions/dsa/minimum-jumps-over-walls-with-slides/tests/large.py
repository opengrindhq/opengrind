# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000


def random_walls(rng):
    # Random climb and slide, and random walls up to the height limit.
    climb = rng.int(2, 1_000_000_000)
    slide = rng.int(1, climb - 1)
    return {"heights": [rng.int(0, 1_000_000_000) for _ in range(N)], "climb": climb, "slide": slide}


def full_walls(rng):
    # Every wall at the height limit, with the smallest net gain: the largest possible answer.
    return {"heights": [1_000_000_000] * N, "climb": 2, "slide": 1}


def rising_walls(rng):
    # Walls rise steadily to just under the height limit, with a small net gain.
    return {"heights": [i * 10_000 for i in range(N)], "climb": 5_000, "slide": 4_999}
