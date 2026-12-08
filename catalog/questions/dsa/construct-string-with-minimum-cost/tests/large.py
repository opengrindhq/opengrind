"""Generators for the small random and large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""

LONG = 50_000


def _letters(rng, alphabet, count):
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(count))


def small_case(rng):
    length = rng.int(1, 8)
    target = _letters(rng, "ab", length)
    words = []
    costs = []
    for _ in range(rng.int(1, 4)):
        words.append(_letters(rng, "ab", rng.int(1, length)))
        costs.append(rng.int(1, 20))
    return {"target": target, "words": words, "costs": costs}


def max_cost(rng):
    return {"target": "a" * LONG, "words": ["a"], "costs": [10_000]}


def many_words(rng):
    # The longest target, and as many words as the total-length limit allows: one letter each.
    target = _letters(rng, "abc", LONG)
    words = [_letters(rng, "abc", 1) for _ in range(LONG)]
    costs = [rng.int(1, 10_000) for _ in range(LONG)]
    return {"target": target, "words": words, "costs": costs}


def mixed_lengths(rng):
    # Two single letters guarantee the target can always be built. The rest are longer words over the same two
    # letters, added until the total-length limit is reached.
    target = _letters(rng, "ab", LONG)
    words = ["a", "b"]
    costs = [rng.int(1, 10_000), rng.int(1, 10_000)]
    total = 2
    while True:
        size = rng.int(2, 12)
        if total + size > LONG:
            break
        words.append(_letters(rng, "ab", size))
        costs.append(rng.int(1, 10_000))
        total += size
    return {"target": target, "words": words, "costs": costs}


def long_word(rng):
    # One very long word that matches the target almost everywhere, so a walk from each position runs far.
    return {"target": "a" * LONG, "words": ["a" * 25_000, "a"], "costs": [rng.int(1, 100), rng.int(5_000, 10_000)]}


def many_lengths(rng):
    # Words a, aa, aaa, ... up to the total-length limit: every position ends hundreds of different words.
    words = ["a" * size for size in range(1, 316)]
    return {"target": "a" * LONG, "words": words, "costs": [rng.int(1, 10_000) for _ in words]}
