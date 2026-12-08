N = 100000
ALPHABET = 'ABCDEF'


def random_grades(rng):
    return {'grades': ''.join(ALPHABET[rng.int(0, 5)] for _ in range(N))}


def all_a(rng):
    return {'grades': 'A' * N}


def half_c_half_f(rng):
    letters = ['C'] * 50000 + ['F'] * 50000
    rng.shuffle(letters)
    return {'grades': ''.join(letters)}
