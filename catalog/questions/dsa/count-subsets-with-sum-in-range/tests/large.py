"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_values(rng):
    values = [rng.int(-10000000, 10000000) for _ in range(30)]
    low = rng.int(-100000000, 0)
    high = rng.int(0, 100000000)
    return {"values": values, "low": low, "high": high}


def positive_values(rng):
    values = [rng.int(1, 10000000) for _ in range(30)]
    low = rng.int(100000000, 150000000)
    high = low + rng.int(0, 50000000)
    return {"values": values, "low": low, "high": high}


def small_values(rng):
    values = [rng.int(-3, 3) for _ in range(30)]
    low = rng.int(-5, 0)
    high = rng.int(0, 5)
    return {"values": values, "low": low, "high": high}
