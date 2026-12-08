"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_subsequences(rng):
    # Every word is a random piece of one 16-letter base word, so long chains exist.
    base = [chr(97 + rng.int(0, 25)) for _ in range(16)]
    words = []
    for _ in range(N):
        k = rng.int(1, 16)
        positions = sorted(rng.sample(list(range(16)), k))
        words.append("".join(base[p] for p in positions))
    return {"words": words}


def repeated_words(rng):
    # Ten different words, each repeated a hundred times.
    pool = ["".join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(1, 16))) for _ in range(10)]
    return {"words": [pool[i % 10] for i in range(N)]}


def single_letters(rng):
    # Every word has one letter, so no word can extend another.
    return {"words": [chr(97 + rng.int(0, 25)) for _ in range(N)]}
