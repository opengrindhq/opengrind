"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def all_max(rng):
    # Every worker asks the largest amount and everyone is hired: the total is about 10^10.
    return {"costs": [100_000] * N, "k": N, "candidates": 1}


def random_costs(rng):
    # Random amounts, with a random number of hires and candidates.
    costs = [rng.int(1, 100_000) for _ in range(N)]
    return {"costs": costs, "k": rng.int(1, N), "candidates": rng.int(1, N)}


def increasing_costs(rng):
    # Amounts rise along the line, so the cheapest workers keep moving in from the left.
    return {"costs": [i + 1 for i in range(N)], "k": N // 2, "candidates": N // 3}
