"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def late_failure(rng):
    # No fuel anywhere and one unit of cost on the last leg: every start runs out at the very end of its lap.
    return {"gas": [0] * N, "cost": [0] * (N - 1) + [1]}


def random_large(rng):
    return {"gas": [rng.int(0, 10_000) for _ in range(N)], "cost": [rng.int(0, 10_000) for _ in range(N)]}


def random_balanced(rng):
    # The same amounts of fuel and cost in a shuffled order, so the total always just covers the trip.
    cost = [rng.int(0, 10_000) for _ in range(N)]
    gas = list(cost)
    rng.shuffle(gas)
    return {"gas": gas, "cost": cost}
