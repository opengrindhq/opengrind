"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def cover_shuffled(rng):
    # The magazine holds every letter of the note and then some, so the answer is true.
    note = [LETTERS[rng.int(0, 25)] for _ in range(N // 2)]
    magazine = list(note) + [LETTERS[rng.int(0, 25)] for _ in range(N // 2)]
    rng.shuffle(magazine)
    return {"ransom_note": "".join(note), "magazine": "".join(magazine)}


def one_short(rng):
    # The note needs one more z than the magazine has, and the magazine is at the length limit.
    return {"ransom_note": "z" * N, "magazine": "z" * (N - 1) + "a"}


def random_letters(rng):
    note = "".join(LETTERS[rng.int(0, 25)] for _ in range(N))
    magazine = "".join(LETTERS[rng.int(0, 25)] for _ in range(N))
    return {"ransom_note": note, "magazine": magazine}
