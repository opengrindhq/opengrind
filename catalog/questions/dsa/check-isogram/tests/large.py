# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100000
LETTERS = 'abcdefghijklmnopqrstuvwxyz'


def long_random(rng):
    pool = LETTERS + LETTERS.upper() + ' 0123456789-'
    return {'text': ''.join(pool[rng.int(0, len(pool) - 1)] for _ in range(N))}


def long_true(rng):
    # Long filler with no letters, then each letter once: an isogram at the size limit.
    filler = '0123456789 -!'
    body = ''.join(filler[rng.int(0, len(filler) - 1)] for _ in range(N - 26))
    return {'text': body + LETTERS}


def long_dup_end(rng):
    # Every letter once, then a capital Q: it repeats the q, found only at the very end.
    filler = ' 0123456789'
    body = ''.join(filler[rng.int(0, len(filler) - 1)] for _ in range(N - 27))
    return {'text': body + LETTERS + 'Q'}
