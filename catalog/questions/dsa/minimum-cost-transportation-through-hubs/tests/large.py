"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def _grid(rng, rows, cols, hi):
    return [[rng.int(0, hi) for _ in range(cols)] for _ in range(rows)]


def small_random(rng):
    n = rng.int(1, 4)
    h = rng.int(1, 3)
    m = rng.int(1, 3)
    return {
        "supply": [rng.int(0, 6) for _ in range(n)],
        "demand": [rng.int(0, 4) for _ in range(m)],
        "hub_capacity": [rng.int(0, 5) for _ in range(h)],
        "to_hub": _grid(rng, n, h, 9),
        "from_hub": _grid(rng, h, m, 9),
    }


def large_random(rng):
    return {
        "supply": [rng.int(0, 10000) for _ in range(100)],
        "demand": [rng.int(0, 1000) for _ in range(100)],
        "hub_capacity": [rng.int(0, 10000) for _ in range(50)],
        "to_hub": _grid(rng, 100, 50, 1000),
        "from_hub": _grid(rng, 50, 100, 1000),
    }


def large_full(rng):
    # Every supplier and hub at the limit; costs still random so the routes differ.
    return {
        "supply": [10000] * 100,
        "demand": [1000] * 100,
        "hub_capacity": [10000] * 50,
        "to_hub": _grid(rng, 100, 50, 1000),
        "from_hub": _grid(rng, 50, 100, 1000),
    }


def large_tight(rng):
    # Demand of 1,000,000 against hub room of at most 150,000: no answer.
    return {
        "supply": [rng.int(5000, 10000) for _ in range(100)],
        "demand": [10000] * 100,
        "hub_capacity": [rng.int(0, 3000) for _ in range(50)],
        "to_hub": _grid(rng, 100, 50, 1000),
        "from_hub": _grid(rng, 50, 100, 1000),
    }
