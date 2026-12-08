"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def big_costs_a(rng):
    # Near the top of the time range, with both costs near their largest values.
    return {"start_at": rng.int(0, 9), "move_cost": rng.int(90_000, 100_000),
            "push_cost": rng.int(90_000, 100_000), "target_seconds": rng.int(6000, 6039)}


def big_costs_b(rng):
    # Any time in range, with the costs spread from one to the limit.
    return {"start_at": rng.int(0, 9), "move_cost": rng.int(1, 100_000),
            "push_cost": rng.int(1, 100_000), "target_seconds": rng.int(1, 6039)}


def big_costs_c(rng):
    # Cheap moves against very dear presses, on a time near the top of the range.
    return {"start_at": rng.int(0, 9), "move_cost": rng.int(1, 10),
            "push_cost": rng.int(99_000, 100_000), "target_seconds": rng.int(5940, 6039)}
