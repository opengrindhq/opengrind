"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_row(rng):
    chars = []
    for _ in range(2000):
        chars.append(chr(97 + rng.int(0, 1)))
    s = "".join(chars)
    words = ["a", "b"]
    costs = [rng.int(1, 10000), rng.int(1, 10000)]
    while len(words) < 1000:
        start = rng.int(0, 1999)
        length = rng.int(1, 20)
        w = s[start:start + length]
        if w not in words:
            words.append(w)
            costs.append(rng.int(1, 10000))
    return {"s": s, "words": words, "costs": costs}


def all_a(rng):
    return {"s": "a" * 2000, "words": ["a"], "costs": [1]}


def alternating_row(rng):
    return {"s": "ab" * 1000, "words": ["a", "b", "ab", "ba"], "costs": [1, 1, 2, 2]}
