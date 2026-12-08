"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_trips(rng):
    trips = []
    for _ in range(N):
        start = rng.int(0, 999)
        end = rng.int(start + 1, 1000)
        trips.append([rng.int(1, 100), start, end])
    return {"trips": trips, "capacity": rng.int(15000, 17000)}


def full_fit(rng):
    # Every trip is the same, so the peak is the sum of all of them: 100,000 people, exactly the limit.
    return {"trips": [[100, 0, 1000] for _ in range(N)], "capacity": 100000}


def full_over(rng):
    # The same trips with one seat fewer than the peak.
    return {"trips": [[100, 0, 1000] for _ in range(N)], "capacity": 99999}
