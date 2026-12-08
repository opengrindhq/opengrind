"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_text(rng):
    letters = "abc"
    s = "".join(letters[rng.int(0, 2)] for _ in range(1000))
    words = []
    for _ in range(30):
        length = rng.int(1, 4)
        start = rng.int(0, 1000 - length)
        words.append(s[start:start + length])
    return {"s": s, "words": words}


def periodic_text(rng):
    s = "ab" * 500
    words = []
    for _ in range(30):
        length = rng.int(1, 3)
        words.append("".join("ab"[rng.int(0, 1)] for _ in range(length)))
    return {"s": s, "words": words}


def no_match_text(rng):
    # Every word ends in b, and s holds no b, so no word occurs.
    s = "a" * 1000
    words = []
    for _ in range(30):
        length = rng.int(0, 5)
        head = "".join("ab"[rng.int(0, 1)] for _ in range(length))
        words.append(head + "b")
    return {"s": s, "words": words}


def long_words(rng):
    letters = "abc"
    s = "".join(letters[rng.int(0, 2)] for _ in range(1000))
    words = []
    for _ in range(30):
        length = rng.int(200, 1000)
        start = rng.int(0, 1000 - length)
        words.append(s[start:start + length])
    return {"s": s, "words": words}
