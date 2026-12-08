"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_grid(rng):
    return {"accounts": [[rng.int(1, 100) for _ in range(50)] for _ in range(50)]}


def max_grid(rng):
    # Every balance at the limit: the largest possible wealth, 50 × 100 for each customer.
    return {"accounts": [[100] * 50 for _ in range(50)]}


def tall_column(rng):
    # Fifty customers with one branch each: the answer is the largest single balance.
    return {"accounts": [[rng.int(1, 100)] for _ in range(50)]}
