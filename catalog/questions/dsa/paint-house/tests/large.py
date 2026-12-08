"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100


def random_costs(rng):
    return {"costs": [[rng.int(1, 20) for _ in range(3)] for _ in range(N)]}


def all_max(rng):
    return {"costs": [[20, 20, 20] for _ in range(N)]}


def red_cheap(rng):
    # Red is cheap in every house, so the best plan alternates red with blue or green.
    return {"costs": [[1, rng.int(10, 20), rng.int(10, 20)] for _ in range(N)]}
