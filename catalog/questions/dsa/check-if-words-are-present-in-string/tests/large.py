# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

ALPHA = 'abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ'


def _letters(rng, n):
    return ''.join(ALPHA[rng.int(0, 51)] for _ in range(n))


def random_text(rng):
    # Random letters with about one space in six, and 1000 different words of 4 to 10 letters.
    text = ''.join(' ' if rng.int(0, 5) == 0 else ALPHA[rng.int(0, 51)] for _ in range(1000))
    words = []
    while len(words) < 1000:
        w = _letters(rng, rng.int(4, 10))
        if w not in words:
            words.append(w)
    return {'s': text, 'words': words}


def many_words(rng):
    # Every word is 10 letters from a two-letter alphabet, and the text is made of the same two letters.
    all_words = []
    for i in range(1024):
        all_words.append(''.join('ab'[(i >> j) & 1] for j in range(10)))
    words = rng.sample(all_words, 1000)
    text = ''.join('ab'[rng.int(0, 1)] for _ in range(1000))
    return {'s': text, 'words': words}


def long_repeat(rng):
    # One long run of a's ending in a single b, with runs of a's, runs of a's ending in b, and b followed by a's.
    text = 'a' * 999 + 'b'
    words = ['a' * k for k in range(1, 11)] + ['a' * k + 'b' for k in range(1, 11)] + ['b' + 'a' * k for k in range(1, 6)]
    return {'s': text, 'words': words}
