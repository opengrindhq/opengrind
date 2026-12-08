N = 100000
LETTERS = 'abcdefghijklmnopqrstuvwxyz'


def random_words(rng):
    words = [''.join([LETTERS[rng.int(0, 25)] for _ in range(rng.int(1, 10))]) for _ in range(N)]
    chars = [LETTERS[rng.int(0, 25)] for _ in range(rng.int(1, 26))]
    return {'words': words, 'chars': chars}


def long_words(rng):
    words = [''.join([LETTERS[rng.int(0, 25)] for _ in range(100)]) for _ in range(1000)]
    chars = rng.sample(list(LETTERS), 13)
    return {'words': words, 'chars': chars}


def max_count_words(rng):
    words = [''.join([LETTERS[rng.int(0, 25)] for _ in range(10)]) for _ in range(N)]
    chars = rng.sample(list(LETTERS), rng.int(1, 26))
    return {'words': words, 'chars': chars}
