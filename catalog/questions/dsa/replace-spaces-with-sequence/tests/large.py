LETTERS = 'abcdefghijklmnopqrstuvwxyz'


def random_text(rng):
    # 100 characters, letters mixed with spaces.
    chars = []
    for _ in range(100):
        k = rng.int(0, 26)
        chars.append(' ' if k == 26 else LETTERS[k])
    return {'text': ''.join(chars)}


def all_spaces(rng):
    # Only spaces: every one becomes its own piece.
    return {'text': ' ' * 100}


def word_row(rng):
    # Runs of five letters separated by single spaces, cut off at 100 characters.
    chars = []
    for i in range(100):
        if i % 6 == 5:
            chars.append(' ')
        else:
            chars.append(LETTERS[rng.int(0, 25)])
    return {'text': ''.join(chars)}
