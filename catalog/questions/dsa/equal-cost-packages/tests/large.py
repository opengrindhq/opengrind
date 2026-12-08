"""Generators for the large tests. Each takes the seeded rng and returns the arguments by name."""

N = 2000


def random_costs(rng):
    return {"item_costs": [rng.int(0, 1000) for _ in range(N)]}


def few_values(rng):
    # Only thirteen distinct costs, so many items repeat and pair up in many ways.
    return {"item_costs": [rng.int(0, 12) * 80 for _ in range(N)]}


def top_costs(rng):
    # Every item at the limit: the largest cost, all equal.
    return {"item_costs": [1000] * N}
