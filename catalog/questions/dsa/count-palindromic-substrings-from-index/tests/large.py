N = 10000


def all_a(rng):
    return {'s': 'a' * N, 'start': 1, 'min_len': 1}


def all_a_full(rng):
    return {'s': 'a' * N, 'start': 1, 'min_len': N}


def random_ab(rng):
    s = ''.join('ab'[rng.int(0, 1)] for _ in range(N))
    return {'s': s, 'start': rng.int(1, N), 'min_len': rng.int(1, 50)}


def random_letters(rng):
    letters = 'abcdefghijklmnopqrstuvwxyz'
    s = ''.join(letters[rng.int(0, 25)] for _ in range(N))
    return {'s': s, 'start': rng.int(1, N), 'min_len': rng.int(1, N)}
