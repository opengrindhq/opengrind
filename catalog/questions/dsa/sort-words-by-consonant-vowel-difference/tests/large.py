"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_sentence(rng):
    letters = 'abcdefghijklmnopqrstuvwxyz'
    words = []
    total = 0
    while True:
        n = rng.int(1, 8)
        word = ''.join(letters[rng.int(0, 25)] for _ in range(n))
        added = n if not words else n + 1
        if total + added > 100000:
            break
        words.append(word)
        total += added
    return {'sentence': ' '.join(words)}


def repeated_pairs(rng):
    # Two words that score the same, repeated: every key ties, so only the alphabetical order differs.
    return {'sentence': ' '.join(['ab', 'ba'] * 16666)}


def long_word(rng):
    # One word at the length limit: 100,000 consonants.
    return {'sentence': 'z' * 100000}
