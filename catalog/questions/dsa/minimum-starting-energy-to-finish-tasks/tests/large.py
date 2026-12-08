"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def all_max(rng):
    # Every task costs and needs the most energy allowed.
    return {"tasks": [[10_000, 10_000] for _ in range(N)]}


def ramp_up(rng):
    # The start requirement climbs steadily; each task's cost is a random amount no higher than it.
    tasks = []
    for i in range(N):
        minimum = 1 + i * 10_000 // N
        tasks.append([rng.int(1, minimum), minimum])
    return {"tasks": tasks}


def random_tasks(rng):
    tasks = []
    for _ in range(N):
        minimum = rng.int(1, 10_000)
        tasks.append([rng.int(1, minimum), minimum])
    return {"tasks": tasks}
