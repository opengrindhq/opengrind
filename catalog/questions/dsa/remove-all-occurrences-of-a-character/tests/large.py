N = 200_000
LETTERS = 'abcdefghijklmnopqrstuvwxyz'


def random_text(rng):
    return {'s': ''.join(LETTERS[rng.int(0, 25)] for _ in range(N)), 'x': 'e'}


def absent_char(rng):
    # The character never appears, so the input must come back unchanged.
    return {'s': ''.join(LETTERS[rng.int(0, 25)] for _ in range(N)), 'x': '#'}


def same_char(rng):
    # Every character is the one being removed: the answer is empty.
    return {'s': 'q' * N, 'x': 'q'}
