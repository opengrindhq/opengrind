"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence:
the constructor's list first, then one query per call. Expected outputs are computed by the build."""

WORDS = 30000
CALLS = 5000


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


def _sequence(words, rng):
    calls, inputs = ["WordDistance"], [[words]]
    for _ in range(CALLS):
        a = words[rng.int(0, len(words) - 1)]
        b = words[rng.int(0, len(words) - 1)]
        while b == a:
            b = words[rng.int(0, len(words) - 1)]
        calls.append("shortest")
        inputs.append([a, b])
    return {"calls": calls, "inputs": inputs}


def max_few_hot(rng):
    vocab = _vocabulary(rng, 1000)
    return _sequence([vocab[rng.int(0, 999)] for _ in range(WORDS)], rng)


def max_mid_vocabulary(rng):
    vocab = _vocabulary(rng, 3000)
    return _sequence([vocab[rng.int(0, 2999)] for _ in range(WORDS)], rng)


def max_all_distinct(rng):
    return _sequence(_vocabulary(rng, WORDS), rng)
