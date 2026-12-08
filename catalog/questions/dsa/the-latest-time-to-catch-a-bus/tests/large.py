"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000
TIME_MAX = 10**9


def random_day(rng):
    # Departures and arrivals spread over the whole range, in no particular order.
    buses = rng.sample(range(2, TIME_MAX + 1), N)
    passengers = rng.sample(range(2, TIME_MAX + 1), N)
    return {"buses": buses, "passengers": passengers, "capacity": rng.int(1, N)}


def tight_stops(rng):
    # Times packed into a small window, so many passengers queue for the same few buses.
    buses = rng.sample(range(2, 200_002), N)
    passengers = rng.sample(range(2, 200_002), N)
    return {"buses": buses, "passengers": passengers, "capacity": 1}


def max_capacity(rng):
    # Every bus can take everyone, so the answer depends on whether the last bus is still free.
    buses = rng.sample(range(2, TIME_MAX + 1), N)
    passengers = rng.sample(range(2, TIME_MAX + 1), N)
    return {"buses": buses, "passengers": passengers, "capacity": N}
