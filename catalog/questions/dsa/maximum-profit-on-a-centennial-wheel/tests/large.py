"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_mix(rng):
    return {
        "customers": [rng.int(0, 50) for _ in range(N)],
        "boarding_cost": rng.int(1, 100),
        "running_cost": rng.int(1, 100),
    }


def full_house(rng):
    # Every arrival brings 50 people, so the line grows and the wheel keeps turning long after the last arrival.
    return {"customers": [50] * N, "boarding_cost": 100, "running_cost": 1}


def costly_idle(rng):
    # Arrivals are rare and each turn costs far more than the boarding fees can pay back.
    return {"customers": [rng.int(0, 1) for _ in range(N)], "boarding_cost": 1, "running_cost": 100}
