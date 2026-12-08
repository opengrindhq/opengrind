"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def dense_letters(rng):
    # Only three letters, so almost every word matches somewhere and matches overlap a lot.
    s = []
    for _ in range(1000):
        s.append(chr(rng.int(97, 99)))
    words = []
    for _ in range(100):
        word = []
        for _ in range(rng.int(1, 10)):
            word.append(chr(rng.int(97, 99)))
        words.append("".join(word))
    return {"s": "".join(s), "words": words}


def repeated_as(rng):
    # The whole string is one letter, and the words are runs of that letter of every length.
    s = []
    for _ in range(1000):
        s.append("a")
    words = []
    for i in range(100):
        length = i % 10 + 1
        words.append("a" * length)
    return {"s": "".join(s), "words": words}


def sparse_letters(rng):
    # Random letters all round, so a ten-letter word almost never appears in the string.
    s = []
    for _ in range(1000):
        s.append(chr(rng.int(97, 122)))
    words = []
    for _ in range(100):
        word = []
        for _ in range(10):
            word.append(chr(rng.int(97, 122)))
        words.append("".join(word))
    return {"s": "".join(s), "words": words}
