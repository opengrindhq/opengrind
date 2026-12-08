N = 1000


def random_binary(rng):
    head = [rng.int(1, 2) for _ in range(N)]
    pattern = [rng.int(1, 2) for _ in range(3)]
    return {'head': head, 'pattern': pattern}


def all_z(rng):
    return {'head': [26] * 999, 'pattern': [26] * 100}


def cycling_row(rng):
    head = [i % 26 + 1 for i in range(N)]
    pattern = list(range(1, 27))
    return {'head': head, 'pattern': pattern}
