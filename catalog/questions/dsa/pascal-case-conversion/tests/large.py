N = 100000


def random_text(rng):
    # Random lowercase letters, with single spaces between words and no space at either end.
    letters = 'abcdefghijklmnopqrstuvwxyz'
    chars = []
    for i in range(N):
        if i > 0 and i < N - 1 and chars[-1] != ' ' and rng.int(0, 6) == 0:
            chars.append(' ')
        else:
            chars.append(letters[rng.int(0, 25)])
    return {'text': ''.join(chars)}


def one_long_word(rng):
    # One word of 100,000 letters.
    return {'text': 'abcdefghij' * 10000}


def many_short_words(rng):
    # 33,333 copies of the same two-letter word.
    return {'text': ' '.join(['ab'] * 33333)}
