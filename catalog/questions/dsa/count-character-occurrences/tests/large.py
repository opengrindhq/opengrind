"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

LETTERS = 'abcdefghijklmnopqrstuvwxyz'
N = 100_000


def random_text(rng):
    s = ''.join([LETTERS[rng.int(0, 25)] for _ in range(N)])
    return {'s': s, 'c': LETTERS[rng.int(0, 25)]}


def all_same_text(rng):
    return {'s': 'z' * N, 'c': 'z'}


def one_match_text(rng):
    chars = ['a'] * N
    chars[rng.int(0, N - 1)] = 'b'
    return {'s': ''.join(chars), 'c': 'b'}
