"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def _word(rng):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(1, 10)))


def _vocabulary(rng, size):
    vocab, seen = [], set()
    while len(vocab) < size:
        w = _word(rng)
        if w not in seen:
            seen.add(w)
            vocab.append(w)
    return vocab


def max_few_words(rng):
    vocab = _vocabulary(rng, 20)
    words = [vocab[rng.int(0, 19)] for _ in range(N)]
    word1, word2 = rng.sample(vocab, 2)
    return {"words": words, "word1": word1, "word2": word2}


def max_equal_words(rng):
    vocab = _vocabulary(rng, 3)
    words = [vocab[rng.int(0, 2)] for _ in range(N)]
    word = vocab[rng.int(0, 2)]
    return {"words": words, "word1": word, "word2": word}


def max_skewed(rng):
    words = [_word(rng) for _ in range(N)]
    words[0] = "start"
    words[N - 1] = "finish"
    return {"words": words, "word1": "start", "word2": "finish"}
