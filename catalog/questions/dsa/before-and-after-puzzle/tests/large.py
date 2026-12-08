# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

VOCAB = [chr(97 + i // 26) + chr(97 + i % 26) for i in range(30)]


def random_phrases(rng):
    phrases = []
    for _ in range(2000):
        k = rng.int(1, 5)
        phrases.append(' '.join(VOCAB[rng.int(0, 29)] for _ in range(k)))
    return {'phrases': phrases}


def word(i):
    s = ''
    i += 1
    while i > 0:
        i, r = divmod(i, 26)
        s = chr(97 + r) + s
    return s


def shuffled_chain(rng):
    phrases = [word(i) + ' ' + word(i + 1) for i in range(2000)]
    rng.shuffle(phrases)
    return {'phrases': phrases}


def repeated_phrase(rng):
    # Every phrase is the same and none can join another, so the answer is empty.
    return {'phrases': ['ab cd'] * 2000}
