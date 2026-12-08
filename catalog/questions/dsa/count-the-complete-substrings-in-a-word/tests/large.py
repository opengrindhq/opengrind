"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
# Up the alphabet and back down, so neighbouring letters are always close and the word is one long piece.
CYCLE = [chr(97 + i) for i in range(26)] + [chr(97 + i) for i in range(24, 0, -1)]


def random_word(rng):
    return {"word": "".join(chr(97 + rng.int(0, 25)) for _ in range(N)), "k": rng.int(1, 3)}


def bounce_word(rng):
    # With k = 1 every window of distinct neighbours counts, so the answer is large.
    return {"word": "".join(CYCLE[i % len(CYCLE)] for i in range(N)), "k": 1}


def small_alphabet(rng):
    return {"word": "".join(chr(97 + rng.int(0, 3)) for _ in range(N)), "k": rng.int(1, 4)}
