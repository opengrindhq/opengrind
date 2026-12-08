"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_threes(rng):
    # 3,300 distinct three-letter words: 9,900 letters in total, under the limit.
    pool = [a + b + c for a in LETTERS for b in LETTERS for c in LETTERS]
    return {"words": rng.sample(pool, 3300)}


def random_fours(rng):
    # 1,990 distinct random four-letter words: 7,960 letters in total.
    seen = set()
    words = []
    while len(words) < 1990:
        w = "".join(LETTERS[rng.int(0, 25)] for _ in range(4))
        if w not in seen:
            seen.add(w)
            words.append(w)
    return {"words": words}


def long_pair(rng):
    # Two long words sharing 4,000 letters: the answers are 4,001 letters each.
    return {"words": ["a" * 4000 + "b" * 998, "a" * 4000 + "c" * 998]}
