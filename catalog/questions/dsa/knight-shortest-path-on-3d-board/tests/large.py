# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 30


def corners_30(rng):
    return {'size': N, 'start': [0, 0, 0], 'target': [N - 1, N - 1, N - 1]}


def random_30(rng):
    start = [rng.int(0, N - 1) for _ in range(3)]
    target = [rng.int(0, N - 1) for _ in range(3)]
    return {'size': N, 'start': start, 'target': target}


def near_corners_30(rng):
    return {'size': N, 'start': [0, N - 1, 0], 'target': [N - 1, 0, N - 2]}
