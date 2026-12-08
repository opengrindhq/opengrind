"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_robots(rng):
    charge = [rng.int(1, 100_000) for _ in range(N)]
    running = [rng.int(1, 100_000) for _ in range(N)]
    return {"charge_times": charge, "running_costs": running, "budget": rng.int(10_000_000, 100_000_000)}


def maxed_robots(rng):
    # Every robot at the top of both ranges, and a budget at the top of its range.
    return {"charge_times": [100_000] * N, "running_costs": [100_000] * N, "budget": 10 ** 15}


def skewed_robots(rng):
    # Most robots are cheap to run, but about one in fifty is very expensive, so runs break in uneven places.
    charge = [rng.int(1, 100) for _ in range(N)]
    running = [100_000 if rng.int(0, 49) == 0 else rng.int(1, 100) for _ in range(N)]
    return {"charge_times": charge, "running_costs": running, "budget": 10 ** 12}
