"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_tasks(rng):
    tasks = []
    for _ in range(2000):
        start = rng.int(1, 2000)
        end = rng.int(start, 2000)
        tasks.append([start, end, rng.int(1, end - start + 1)])
    return {"tasks": tasks}


def full_window_tasks(rng):
    # Every window covers the whole range, so the tasks differ only in how long they run.
    return {"tasks": [[1, 2000, rng.int(1, 2000)] for _ in range(2000)]}
