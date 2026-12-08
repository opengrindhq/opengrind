"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000
MAX_TIME = 10**9


def random_jobs(rng):
    start_time, end_time, profit = [], [], []
    for _ in range(N):
        start = rng.int(1, MAX_TIME - 10**6)
        start_time.append(start)
        end_time.append(start + rng.int(1, 10**6))
        profit.append(rng.int(1, 10**4))
    return {"start_time": start_time, "end_time": end_time, "profit": profit}


def dense_overlap(rng):
    # Short windows packed into a small stretch of time: almost every pair of jobs clashes.
    start_time, end_time, profit = [], [], []
    for _ in range(N):
        start = rng.int(1, 10**6)
        start_time.append(start)
        end_time.append(start + rng.int(1, 10**5))
        profit.append(rng.int(1, 10**4))
    return {"start_time": start_time, "end_time": end_time, "profit": profit}


def chain(rng):
    # Each job starts exactly when the previous one ends, so every job can be taken.
    start_time = [i * 10_000 + 1 for i in range(N)]
    end_time = [s + 10_000 for s in start_time]
    profit = [rng.int(1, 10**4) for _ in range(N)]
    return {"start_time": start_time, "end_time": end_time, "profit": profit}
