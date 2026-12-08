# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

LETTERS = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ'
SYMBOLS = [c for c in LETTERS] + [c + c.lower() for c in LETTERS]


def random_word(rng):
    # Build the word from random symbols, then cut it to the length limit.
    pieces = []
    total = 0
    while total < 5000:
        piece = SYMBOLS[rng.int(0, len(SYMBOLS) - 1)]
        pieces.append(piece)
        total += len(piece)
    return {'word': ''.join(pieces)[:5000], 'symbols': list(SYMBOLS)}


def all_a(rng):
    # The longest word, with a count that grows like Fibonacci, so the modulo matters.
    return {'word': 'A' * 5000, 'symbols': ['A', 'AA']}


def no_way_long(rng):
    # The last letter is not a symbol, so the count is zero.
    return {'word': 'Q' * 4999 + 'x', 'symbols': ['Q', 'QQ']}
