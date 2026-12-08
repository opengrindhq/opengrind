LETTERS = 'abcdefghijklmnopqrstuvwxyz'
N = 1000


def random_text(rng):
    return {'s': ''.join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def same_letter(rng):
    return {'s': 'q' * N}


def cycling(rng):
    return {'s': ''.join(LETTERS[i % 26] for i in range(N))}
