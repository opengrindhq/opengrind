"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000
MAX = 200_000


def random_load(rng):
    servers = [rng.int(1, MAX) for _ in range(N)]
    tasks = [rng.int(1, MAX) for _ in range(N)]
    return {"servers": servers, "tasks": tasks}


def equal_servers(rng):
    # Every server weighs the same, so only the index decides, and the queue backs up.
    tasks = [rng.int(1, MAX) for _ in range(N)]
    return {"servers": [1] * N, "tasks": tasks}


def heavy_tasks(rng):
    # Every task takes the longest time allowed, so most tasks wait for a server to free up.
    servers = [rng.int(1, MAX) for _ in range(N)]
    return {"servers": servers, "tasks": [MAX] * N}
