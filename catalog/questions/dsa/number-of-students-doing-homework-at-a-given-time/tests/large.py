"""Generators for large tests. Uses harness rng methods."""

N = 100


def large_all_active(rng):
    return {"start_time": [1] * N, "end_time": [1000] * N, "query_time": 500}


def large_random(rng):
    st = [rng.int(1, 900) for _ in range(N)]
    et = [rng.int(st[i], 1000) for i in range(N)]
    return {"start_time": st, "end_time": et, "query_time": rng.int(1, 1000)}
