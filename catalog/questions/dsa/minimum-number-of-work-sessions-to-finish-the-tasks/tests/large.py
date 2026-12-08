"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 14


def random_tasks(rng):
    tasks = [rng.int(1, 10) for _ in range(N)]
    return {"tasks": tasks, "session_time": rng.int(max(tasks), 15)}


def all_tens(rng):
    # Every task at the top limit: only one fits in a session.
    return {"tasks": [10] * N, "session_time": 15}


def all_sevens(rng):
    # Every task the same, and two fit exactly in each session.
    return {"tasks": [7] * N, "session_time": 14}
