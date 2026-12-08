"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_costs(rng):
    return {"n": N, "cost": [[rng.int(0, 100_000) for _ in range(3)] for _ in range(N)]}


def flat_costs(rng):
    # Every paint costs the limit, so every valid painting costs the same and the answer is as large as it gets.
    return {"n": N, "cost": [[100_000, 100_000, 100_000] for _ in range(N)]}


def few_values(rng):
    # Costs only from 0 to 5, so many different paintings tie for the cheapest.
    return {"n": N, "cost": [[rng.int(0, 5) for _ in range(3)] for _ in range(N)]}
