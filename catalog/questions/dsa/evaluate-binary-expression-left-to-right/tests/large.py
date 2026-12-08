"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 99_999


def random_expr(rng):
    parts = []
    for i in range(N):
        if i % 2 == 0:
            parts.append(str(rng.int(0, 1)))
        else:
            parts.append('ABC'[rng.int(0, 2)])
    return {'s': ''.join(parts)}


def all_xor(rng):
    parts = []
    for i in range(N):
        if i % 2 == 0:
            parts.append(str(rng.int(0, 1)))
        else:
            parts.append('C')
    return {'s': ''.join(parts)}


def and_ones(rng):
    # Every digit is 1 and every operator is AND, so the answer is 1.
    return {'s': '1A' * ((N - 1) // 2) + '1'}
