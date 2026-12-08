"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_tasks(rng):
    return {"tasks": [[rng.int(0, 10_000), rng.int(1, 10_000)] for _ in range(N)], "total_time": rng.int(200_000, 400_000)}


def far_tasks(rng):
    # Every spot at the farthest limit; the budget is large enough for many of the tasks.
    return {"tasks": [[10_000, rng.int(1, 10_000)] for _ in range(N)], "total_time": rng.int(100_000_000, 1_000_000_000)}


def unit_tasks(rng):
    return {"tasks": [[rng.int(0, 10_000), 1] for _ in range(N)], "total_time": rng.int(1_000, 20_000)}
