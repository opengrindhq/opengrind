"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_words(rng):
    words = [''.join(chr(97 + rng.int(0, 1)) for _ in range(rng.int(1, 10))) for _ in range(1000)]
    s = ''.join(chr(97 + rng.int(0, 1)) for _ in range(10))
    return {"words": words, "s": s}


def prefix_heavy(rng):
    s = ''.join(chr(97 + rng.int(0, 1)) for _ in range(10))
    words = [s[:rng.int(1, 10)] for _ in range(900)]
    words += [''.join(chr(97 + rng.int(0, 1)) for _ in range(rng.int(1, 10))) for _ in range(100)]
    rng.shuffle(words)
    return {"words": words, "s": s}


def every_prefix(rng):
    s = "abcdefghij"
    words = [s[:rng.int(1, 10)] for _ in range(1000)]
    return {"words": words, "s": s}
