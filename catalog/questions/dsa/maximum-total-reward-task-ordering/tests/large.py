"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100000


def random_work(rng):
    return {'durations': [rng.int(1, 100000) for _ in range(N)], 'deadlines': [rng.int(1, 100000) for _ in range(N)]}


def max_values(rng):
    return {'durations': [100000] * N, 'deadlines': [100000] * N}


def short_tasks(rng):
    return {'durations': [rng.int(1, 10) for _ in range(N)], 'deadlines': [rng.int(90000, 100000) for _ in range(N)]}
