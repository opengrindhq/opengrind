"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_pool(rng):
    # Short words over two letters: many neighbours are anagrams, and some runs are long.
    words = []
    for _ in range(N):
        length = rng.int(1, 10)
        words.append("".join("ab"[rng.int(0, 1)] for _ in range(length)))
    return {"words": words}


def grouped(rng):
    # Runs of shuffled copies of one base word, so the removals are spread across the whole list.
    words = []
    while len(words) < N:
        base = [chr(97 + rng.int(0, 25)) for _ in range(rng.int(1, 10))]
        for _ in range(rng.int(1, 5)):
            copy = base[:]
            rng.shuffle(copy)
            words.append("".join(copy))
    return {"words": words[:N]}


def long_words(rng):
    # Every word at the length limit, mostly with no anagram next to it.
    return {"words": ["".join(chr(97 + rng.int(0, 25)) for _ in range(10)) for _ in range(N)]}
