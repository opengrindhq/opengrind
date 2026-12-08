N = 100000
ALPHABET = 'ab c,;'
LETTERS = 'abcdefghijklmnopqrstuvwxyz'


def random_text(rng):
    chars = [ALPHABET[rng.int(0, len(ALPHABET) - 1)] for _ in range(N)]
    return {'text': ''.join(chars), 'delimiters': ',; '}


def long_words(rng):
    pieces = []
    total = 0
    while total < N:
        size = rng.int(1, 30)
        word = ''.join(LETTERS[rng.int(0, 25)] for _ in range(size))
        pieces.append(word)
        pieces.append(',')
        total += size + 1
    return {'text': ''.join(pieces)[:N], 'delimiters': ','}


def all_delimiters(rng):
    # Only delimiters: no token at all, so the answer is the empty list.
    return {'text': ',;' * (N // 2), 'delimiters': ',;'}
