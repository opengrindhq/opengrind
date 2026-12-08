"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N_WORDS = 100
WIDTH = 1000


def random_words(rng):
    return {"strs": ["".join(chr(97 + rng.int(0, 25)) for _ in range(WIDTH)) for _ in range(N_WORDS)]}


def sorted_words(rng):
    # Every column is built top to bottom in order, so none is deleted.
    columns = [sorted(rng.int(0, 25) for _ in range(N_WORDS)) for _ in range(WIDTH)]
    return {"strs": ["".join(chr(97 + columns[c][r]) for c in range(WIDTH)) for r in range(N_WORDS)]}


def reversed_words(rng):
    # Every column is built top to bottom from high letters to low, so every column is deleted.
    columns = [sorted((rng.int(0, 25) for _ in range(N_WORDS)), reverse=True) for _ in range(WIDTH)]
    return {"strs": ["".join(chr(97 + columns[c][r]) for c in range(WIDTH)) for r in range(N_WORDS)]}
