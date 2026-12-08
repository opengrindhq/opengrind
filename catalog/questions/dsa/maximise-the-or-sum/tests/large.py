N = 100000


def random_pair(rng):
    return {'arr1': [rng.int(1, 1000000000) for _ in range(N)], 'arr2': [rng.int(1, 1000000000) for _ in range(N)]}


def full_limits(rng):
    return {'arr1': [1000000000] * N, 'arr2': [1000000000] * N}


def powers_of_two(rng):
    return {'arr1': [1 << (i % 30) for i in range(N)], 'arr2': [1 << ((i * 7) % 30) for i in range(N)]}
