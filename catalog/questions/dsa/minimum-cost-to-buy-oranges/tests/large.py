"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name. Expected outputs are computed by the build, never written here."""


def random_costs(rng):
    return {"cost": [rng.int(-1, 1000000) for _ in range(1000)], "w": 1000}


def only_small(rng):
    # Only the 1 kg packet and three heavier ones are sold; every other packet is unavailable.
    cost = [-1] * 1000
    cost[0] = 1000000
    for _ in range(3):
        cost[rng.int(1, 999)] = rng.int(900000, 1000000)
    return {"cost": cost, "w": 1000}
