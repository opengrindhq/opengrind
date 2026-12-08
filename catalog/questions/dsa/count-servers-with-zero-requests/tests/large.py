"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_logs(rng):
    # Random servers and times across the whole range, with the widest window the limits allow.
    logs = [[rng.int(1, N), rng.int(1, 10**6)] for _ in range(N)]
    queries = [rng.int(N + 1, 10**6) for _ in range(N)]
    return {"n": N, "logs": logs, "x": N, "queries": queries}


def busy_few(rng):
    # Only a few hundred servers ever send requests, all inside a short stretch of time, so counts stay small.
    logs = [[rng.int(1, 300), rng.int(1, 5000)] for _ in range(N)]
    queries = [rng.int(5001, 10**6) for _ in range(N)]
    return {"n": N, "logs": logs, "x": 5000, "queries": queries}


def one_each(rng):
    # Every server sends exactly one request, at a random time, with a short window and queries at random times.
    times = [rng.int(1, 10**6) for _ in range(N)]
    logs = [[i + 1, times[i]] for i in range(N)]
    queries = [rng.int(100_001, 10**6) for _ in range(N)]
    return {"n": N, "logs": logs, "x": 100_000, "queries": queries}
