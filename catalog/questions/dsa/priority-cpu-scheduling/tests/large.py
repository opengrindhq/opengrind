# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 10000


def random_max(rng):
    return {'burst': [rng.int(1, 10000) for _ in range(N)], 'priority': [rng.int(1, 10000) for _ in range(N)]}


def shuffled_priorities(rng):
    # Every priority is different, so there are no ties and the order comes only from the values.
    priority = list(range(1, N + 1))
    rng.shuffle(priority)
    return {'burst': [rng.int(1, 10000) for _ in range(N)], 'priority': priority}


def max_all_equal(rng):
    # Every process is the same, at the largest burst and priority, so the turnaround times reach 10^8.
    return {'burst': [10000] * N, 'priority': [10000] * N}
