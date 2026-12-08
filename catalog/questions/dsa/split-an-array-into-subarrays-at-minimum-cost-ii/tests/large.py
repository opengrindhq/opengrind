"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_costs(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)], "k": 3000, "dist": 50000}


def rising_costs(rng):
    # Values rise steadily, so the cheapest starts sit in the early part and no shortcut skips the scan.
    return {"nums": [i * 10_000 for i in range(1, N + 1)], "k": 50000, "dist": 60000}


def top_costs(rng):
    # Every value at the limit and every piece used: the largest possible answer.
    return {"nums": [1_000_000_000] * N, "k": N, "dist": N - 2}
