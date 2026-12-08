# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100


def random_row(rng):
    return {'s': ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def sawtooth_row(rng):
    return {'s': ''.join(chr(97 + (i * 7) % 26) for i in range(N))}


def full_row(rng):
    return {'s': 'z' * N}
