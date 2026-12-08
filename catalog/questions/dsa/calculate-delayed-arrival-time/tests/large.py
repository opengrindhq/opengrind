"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def late_full_day(rng):
    # The longest delay possible, on a random arrival hour.
    return {"arrival_time": rng.int(1, 23), "delayed_time": 24}


def random_pair(rng):
    return {"arrival_time": rng.int(1, 23), "delayed_time": rng.int(1, 24)}


def near_midnight(rng):
    # Long delays on late arrivals, so the total passes midnight and often lands on it.
    return {"arrival_time": rng.int(15, 22), "delayed_time": rng.int(15, 23)}
