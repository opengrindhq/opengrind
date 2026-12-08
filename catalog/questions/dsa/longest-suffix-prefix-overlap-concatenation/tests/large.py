LETTERS = 'abcdefghijklmnopqrstuvwxyz'
N = 100_000


def random_pair(rng):
    first = ''.join(LETTERS[rng.int(0, 25)] for _ in range(N))
    second = ''.join(LETTERS[rng.int(0, 25)] for _ in range(N))
    return {'str1': first, 'str2': second}


def long_overlap(rng):
    # str2 starts with the last 50,000 characters of str1, so the overlap is at least 50,000.
    base = ''.join('ab'[rng.int(0, 1)] for _ in range(N))
    tail = ''.join('ab'[rng.int(0, 1)] for _ in range(N // 2))
    return {'str1': base, 'str2': base[N // 2:] + tail}


def long_run(rng):
    # str1 is all 'a'; str2 is 'a' everywhere except its last character.
    return {'str1': 'a' * N, 'str2': 'a' * (N - 1) + 'b'}
