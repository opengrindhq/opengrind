# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100000
ALPHABET = 'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789'


def random_mix(rng):
    return {'s': ''.join([ALPHABET[rng.int(0, 61)] for _ in range(N)])}


def all_z(rng):
    # Every character is Z: the longest possible output, 200,000 characters.
    return {'s': 'Z' * N}


def letters_and_nines(rng):
    chars = ['Z', '9'] * (N // 2)
    rng.shuffle(chars)
    return {'s': ''.join(chars)}
