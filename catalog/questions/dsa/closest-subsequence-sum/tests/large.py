"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_mix(rng):
    return {
        "nums": [rng.int(-10_000_000, 10_000_000) for _ in range(40)],
        "goal": rng.int(-1_000_000_000, 1_000_000_000),
    }


def alternating_extremes(rng):
    # Forty numbers at the limits, switching sign each time, with a goal near the top of its range.
    return {
        "nums": [10_000_000 if i % 2 == 0 else -10_000_000 for i in range(40)],
        "goal": 999_999_999,
    }


def small_values(rng):
    # Small numbers repeat a lot and their sums pile up on a few totals, so zero and ties come up often.
    return {
        "nums": [rng.int(-3, 3) for _ in range(40)],
        "goal": rng.int(-5, 5),
    }
