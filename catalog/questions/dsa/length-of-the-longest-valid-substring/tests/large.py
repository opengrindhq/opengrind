"""Generators for the large tests: 100,000-letter words and 100,000 forbidden strings, drawn from the harness's seeded rng."""

N = 100_000


def all_a(rng):
    # Nothing forbidden appears in the word, so the whole word is valid.
    return {"word": "a" * N, "forbidden": ["b"]}


def small_alphabet(rng):
    # Three letters only, so forbidden strings turn up constantly and the valid stretches stay short.
    word = "".join("abc"[rng.int(0, 2)] for _ in range(N))
    forbidden = ["".join("abc"[rng.int(0, 2)] for _ in range(rng.int(2, 6))) for _ in range(N)]
    return {"word": word, "forbidden": forbidden}


def wide_alphabet(rng):
    # All 26 letters, with longer forbidden strings, so the valid stretches run longer.
    letters = "abcdefghijklmnopqrstuvwxyz"
    word = "".join(letters[rng.int(0, 25)] for _ in range(N))
    forbidden = ["".join(letters[rng.int(0, 25)] for _ in range(rng.int(6, 10))) for _ in range(N)]
    return {"word": word, "forbidden": forbidden}
