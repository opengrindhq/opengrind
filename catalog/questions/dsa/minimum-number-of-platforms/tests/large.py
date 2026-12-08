"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    arrival, departure = [], []
    for _ in range(N):
        a = rng.int(0, 2359)
        arrival.append(a)
        departure.append(rng.int(a, 2359))
    return {"arrival": arrival, "departure": departure}


def whole_day_row(rng):
    # Every train is in the station all day: the largest possible answer, one platform per train.
    return {"arrival": [0] * N, "departure": [2359] * N}


def staggered_row(rng):
    # Trains arrive in order, a few minutes apart, and each stays a short while.
    arrival = [i * 2329 // N for i in range(N)]
    departure = [a + rng.int(0, 30) for a in arrival]
    return {"arrival": arrival, "departure": departure}
