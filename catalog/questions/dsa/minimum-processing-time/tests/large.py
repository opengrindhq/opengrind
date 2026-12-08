"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

PROCESSORS = 25000


def random_loads(rng):
    # Free times and task lengths spread over the whole range.
    return {
        "processor_time": [rng.int(0, 10**9) for _ in range(PROCESSORS)],
        "tasks": [rng.int(1, 10**9) for _ in range(4 * PROCESSORS)],
    }


def short_tasks(rng):
    # Mostly short tasks with many repeats, and one long task dropped in at a random place.
    tasks = [rng.int(1, 100) for _ in range(4 * PROCESSORS)]
    tasks[rng.int(0, 4 * PROCESSORS - 1)] = 10**9
    return {
        "processor_time": [rng.int(0, 10**6) for _ in range(PROCESSORS)],
        "tasks": tasks,
    }


def all_at_limit(rng):
    # Every free time and every task at the largest value: the answer is the largest possible sum.
    return {
        "processor_time": [10**9] * PROCESSORS,
        "tasks": [10**9] * (4 * PROCESSORS),
    }
