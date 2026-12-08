"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

K = 26
N = 300


def _sorted_words(rng, count, min_len, max_len):
    # Pick a hidden alphabet order, make random words, and sort them by that order.
    order = list(range(K))
    rng.shuffle(order)
    rank = [0] * K
    for pos, letter in enumerate(order):
        rank[letter] = pos
    words = []
    for _ in range(count):
        length = rng.int(min_len, max_len)
        words.append([rng.int(0, K - 1) for _ in range(length)])
    words.sort(key=lambda w: [rank[c] for c in w])
    return ["".join(chr(97 + c) for c in w) for w in words]


def random_consistent(rng):
    return {"words": _sorted_words(rng, N, 1, 50), "k": K}


def same_word(rng):
    w = "".join(chr(97 + rng.int(0, K - 1)) for _ in range(10))
    return {"words": [w] * N, "k": K}


def long_words(rng):
    return {"words": _sorted_words(rng, N, 50, 50), "k": K}
