"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
TOP = 1_000_000


def random_days(rng):
    return {
        "departure_costs": [rng.int(0, TOP) for _ in range(N)],
        "return_costs": [rng.int(0, TOP) for _ in range(N)],
    }


def falling_days(rng):
    # The cheapest departure so far changes on every day.
    return {
        "departure_costs": [TOP - i * 10 for i in range(N)],
        "return_costs": [i * 10 for i in range(N)],
    }


def top_days(rng):
    return {"departure_costs": [TOP] * N, "return_costs": [TOP] * N}
