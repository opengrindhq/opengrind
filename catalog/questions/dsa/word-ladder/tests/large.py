"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LENGTH = 10
LIMIT = 5000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_text(rng, alphabet, length):
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(length))


def long_chain(rng):
    # A chain of 4,000 words, each one letter from the last, with 1,000 unrelated words added.
    start = "a" * LENGTH
    seen = {start}
    chain = []
    word = start
    while len(chain) < 4000:
        i = rng.int(0, LENGTH - 1)
        candidate = word[:i] + LETTERS[rng.int(0, 25)] + word[i + 1:]
        if candidate not in seen:
            seen.add(candidate)
            chain.append(candidate)
            word = candidate
    words = list(chain)
    while len(words) < LIMIT:
        candidate = random_text(rng, LETTERS, LENGTH)
        if candidate not in seen:
            seen.add(candidate)
            words.append(candidate)
    rng.shuffle(words)
    return {"begin_word": start, "end_word": chain[-1], "word_list": words}


def dense_words(rng):
    # Five-letter words from eight letters: so many one-letter neighbours that the search fans out widely.
    alphabet = "abcdefgh"
    seen = set()
    words = []
    while len(words) < LIMIT:
        candidate = random_text(rng, alphabet, 5)
        if candidate not in seen:
            seen.add(candidate)
            words.append(candidate)
    begin = random_text(rng, alphabet, 5)
    while begin in seen:
        begin = random_text(rng, alphabet, 5)
    return {"begin_word": begin, "end_word": words[rng.int(0, LIMIT - 1)], "word_list": words}


def random_words(rng):
    # Unrelated ten-letter words: no ladder exists, so every search has to cover the whole graph.
    seen = set()
    words = []
    while len(words) < LIMIT:
        candidate = random_text(rng, LETTERS, LENGTH)
        if candidate not in seen:
            seen.add(candidate)
            words.append(candidate)
    begin = random_text(rng, LETTERS, LENGTH)
    while begin in seen:
        begin = random_text(rng, LETTERS, LENGTH)
    return {"begin_word": begin, "end_word": words[rng.int(0, LIMIT - 1)], "word_list": words}
