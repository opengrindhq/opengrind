"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_jobs(rng):
    difficulty = [rng.int(1, 100_000) for _ in range(N)]
    profit = [rng.int(1, 100_000) for _ in range(N)]
    worker = [rng.int(1, 100_000) for _ in range(N)]
    return {"difficulty": difficulty, "profit": profit, "worker": worker}


def all_top_workers(rng):
    # Every worker can reach the hardest job, so each one's choice is the best job in the whole list.
    difficulty = [rng.int(1, 100_000) for _ in range(N)]
    profit = [rng.int(1, 100_000) for _ in range(N)]
    return {"difficulty": difficulty, "profit": profit, "worker": [100_000] * N}


def steep_ladder(rng):
    # Harder jobs pay less, so a worker's best job is usually one of the easy ones.
    difficulty = [1 + i * 10 for i in range(N)]
    profit = [100_000 - i * 10 for i in range(N)]
    worker = [rng.int(1, 100_000) for _ in range(N)]
    return {"difficulty": difficulty, "profit": profit, "worker": worker}
