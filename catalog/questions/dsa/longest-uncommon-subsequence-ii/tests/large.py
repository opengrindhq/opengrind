"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_words(rng):
    # Fifty words of random length over the whole alphabet.
    words = []
    for _ in range(N):
        length = rng.int(1, 10)
        words.append("".join(chr(97 + rng.int(0, 25)) for _ in range(length)))
    return {"strs": words}


def binary_words(rng):
    # Fifty words over two letters only, so many of them hide inside one another.
    words = []
    for _ in range(N):
        length = rng.int(1, 10)
        words.append("".join("ab"[rng.int(0, 1)] for _ in range(length)))
    return {"strs": words}


def nested_runs(rng):
    # Runs of one letter, each length from 1 to 10 repeated five times, in a shuffled order.
    words = ["a" * k for k in range(1, 11)] * 5
    rng.shuffle(words)
    return {"strs": words}
