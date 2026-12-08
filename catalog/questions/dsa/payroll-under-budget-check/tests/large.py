"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_week(rng):
    return {
        "hours": [rng.int(0, 168) for _ in range(N)],
        "budget": rng.int(0, 10_000_000_000),
        "hourly_rate": rng.int(1, 1000),
    }


def full_week(rng):
    # Every employee at the limits; the budget is exactly the total, so the answer is false.
    return {"hours": [168] * N, "budget": 23_200_000_000, "hourly_rate": 1000}


def under_forty_crew(rng):
    return {
        "hours": [rng.int(0, 40) for _ in range(N)],
        "budget": rng.int(0, 4_000_000_000),
        "hourly_rate": rng.int(1, 1000),
    }
