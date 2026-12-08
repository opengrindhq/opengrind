# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100_000


def random_students(rng):
    return {'names': ['s' + str(i) for i in range(N)], 'scores': [rng.int(0, 100) for _ in range(N)]}


def all_pass(rng):
    return {'names': ['s' + str(i) for i in range(N)], 'scores': [100] * N}


def none_pass(rng):
    return {'names': ['s' + str(i) for i in range(N)], 'scores': [80] * N}
