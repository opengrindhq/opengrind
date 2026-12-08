"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_random(rng):
    # Words are pieces of one shared base string, so many of them start the same way.
    base = "".join(chr(97 + rng.int(0, 25)) for _ in range(1000))
    words = []
    for _ in range(1000):
        start = rng.int(0, 999)
        length = rng.int(1, 1000)
        words.append(base[start:start + length])
    return {"words": words}


def max_same(rng):
    return {"words": ["a" * 1000] * 1000}


def max_binary(rng):
    # Every rotation of one two-letter word: 1,000 words of length 1,000.
    base = "".join("ab"[rng.int(0, 1)] for _ in range(1000))
    return {"words": [base[i:] + base[:i] for i in range(1000)]}
