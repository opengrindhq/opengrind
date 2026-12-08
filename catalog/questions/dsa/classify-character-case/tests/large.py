"""Generators for the random tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

UPPER = 'BCDEFGHIJKLNOPRSTUVWXY'
LOWER = 'bcdefghijlmopqrstuvwxy'
SYMBOLS = '!$%&*+-./:;<=>?'


def random_char(rng):
    pool = UPPER + LOWER + SYMBOLS
    return {'ch': pool[rng.int(0, len(pool) - 1)]}


def random_symbol(rng):
    return {'ch': SYMBOLS[rng.int(0, len(SYMBOLS) - 1)]}
