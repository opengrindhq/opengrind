# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"


def random_text(rng):
    # Mixed letters and single spaces, at the length limit.
    out = []
    for _ in range(100000):
        if rng.int(0, 4) == 0:
            out.append(" ")
        else:
            out.append(LETTERS[rng.int(0, 51)])
    return {"s": "".join(out)}


def palindrome_run(rng):
    # 50,000 one-letter words: every word counts, at the length limit.
    return {"s": "a " * 50000}


def spaced_words(rng):
    # Short lowercase words separated by one to three spaces, cut to at most 100,000 characters.
    parts = []
    total = 0
    while total < 99000:
        length = rng.int(1, 6)
        chars = [LETTERS[rng.int(0, 25)] for _ in range(length)]
        gap = " " * rng.int(1, 3)
        parts.append("".join(chars))
        parts.append(gap)
        total += length + len(gap)
    return {"s": "".join(parts)[:100000]}
