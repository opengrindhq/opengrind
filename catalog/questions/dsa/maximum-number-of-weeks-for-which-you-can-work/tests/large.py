"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_projects(rng):
    return {"milestones": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def one_dominant(rng):
    # One project holds the top count and the rest are small, so the answer is the lopsided case.
    return {"milestones": [1_000_000_000] + [rng.int(1, 10) for _ in range(N - 1)]}


def all_at_limit(rng):
    # Every project at the largest count: the total is 10^14, past what a 32-bit number holds.
    return {"milestones": [1_000_000_000] * N}
