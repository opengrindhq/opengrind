"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

S_LEN = 50_000
WORDS = 5_000


def _letters(rng, count, alphabet):
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(count))


def random_mixed(rng):
    # s uses only five letters. Half the words are taken from s itself, so they match. The other half are
    # random over all 26 letters, so nearly all of them fail.
    s = _letters(rng, S_LEN, "abcde")
    words = []
    for i in range(WORDS):
        length = rng.int(1, 50)
        if i % 2 == 0:
            positions = sorted(rng.sample(range(S_LEN), length))
            words.append("".join(s[p] for p in positions))
        else:
            words.append(_letters(rng, length, "abcdefghijklmnopqrstuvwxyz"))
    return {"s": s, "words": words}


def all_a(rng):
    # The string is all a's, so every word made of a's matches. The answer is the largest possible.
    return {"s": "a" * S_LEN, "words": ["a" * rng.int(1, 50) for _ in range(WORDS)]}


def ab_alternating(rng):
    # The string repeats ab, and the words mix a, b and c. Any word with a c can never match.
    s = "ab" * (S_LEN // 2)
    words = [_letters(rng, rng.int(1, 50), "abc") for _ in range(WORDS)]
    return {"s": s, "words": words}
