'''Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.'''

N = 100_000
LETTERS = 'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ'
ROMAN = [(1000, 'M'), (900, 'CM'), (500, 'D'), (400, 'CD'), (100, 'C'), (90, 'XC'), (50, 'L'), (40, 'XL'), (10, 'X'), (9, 'IX'), (5, 'V'), (4, 'IV'), (1, 'I')]


def to_roman(n):
    out = ''
    for value, symbol in ROMAN:
        while n >= value:
            out += symbol
            n -= value
    return out


def entry(rng, value):
    length = rng.int(1, 20)
    name = ''.join(LETTERS[rng.int(0, 51)] for _ in range(length))
    return name + ' ' + to_roman(value)


def random_row(rng):
    return {'entries': [entry(rng, rng.int(1, 3999)) for _ in range(N)]}


def descending_row(rng):
    # Numerals fall from 3999 towards 1, so the input leans towards decreasing score order.
    return {'entries': [entry(rng, 3999 - i * 3999 // N) for i in range(N)]}


def max_numerals(rng):
    # Every numeral is MMMCMXCIX, so the scores differ only by name length.
    return {'entries': [entry(rng, 3999) for _ in range(N)]}
