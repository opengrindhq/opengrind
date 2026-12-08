"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_costs(rng):
    # Both arrays drawn at random over the full range, with k anywhere in its range.
    nums = [rng.int(1, 1000) for _ in range(N)]
    cost = [rng.int(1, 1000) for _ in range(N)]
    return {"nums": nums, "cost": cost, "k": rng.int(1, 1000)}


def top_values(rng):
    # Every number and cost at the largest value, so the prices are as large as they can get.
    return {"nums": [1000] * N, "cost": [1000] * N, "k": 1000}


def climbing(rng):
    # Numbers climb while costs fall, so the best cut is far from the ends.
    return {"nums": [i + 1 for i in range(N)], "cost": [1000 - i for i in range(N)], "k": 1}
