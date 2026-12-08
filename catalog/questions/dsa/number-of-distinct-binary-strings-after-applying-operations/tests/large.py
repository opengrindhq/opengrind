# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_row(rng):
    bits = ['1' if rng.int(0, 1) == 1 else '0' for _ in range(N)]
    return {'s': ''.join(bits), 'k': rng.int(2, 1000)}


def alternating_row(rng):
    return {'s': '01' * (N // 2), 'k': rng.int(2, 50)}


def ones_row(rng):
    return {'s': '1' * N, 'k': 1}


def zeros_forty(rng):
    return {'s': '0' * 40, 'k': 1}
