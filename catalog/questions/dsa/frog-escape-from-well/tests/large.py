"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def fine_steps(rng):
    # Net gain of 1 cm per cycle at the limits: a step-by-step simulation needs about a billion jumps.
    return {"depth": 1_000_000_000, "up": 2, "down": 1}


def random_well(rng):
    up = rng.int(2, 1_000_000_000)
    down = rng.int(1, up - 1)
    depth = rng.int(900_000_000, 1_000_000_000)
    return {"depth": depth, "up": up, "down": down}
