"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30_000


def random_big(rng):
    # Both lists at the limit with random positions across the whole range.
    return {
        "houses": [rng.int(1, 1_000_000_000) for _ in range(N)],
        "heaters": [rng.int(1, 1_000_000_000) for _ in range(N)],
    }


def few_heaters(rng):
    # Many houses but only three heaters, so most houses are far from any heater.
    return {
        "houses": [rng.int(1, 1_000_000_000) for _ in range(N)],
        "heaters": [rng.int(1, 1_000_000_000) for _ in range(3)],
    }
