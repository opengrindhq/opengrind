"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000
LETTERS = list("abcdefghijklmnopqrstuvwxyz")


def random_words(rng):
    # Start words are random sets of letters. Half the targets are a start word with one new letter added.
    starts = ["".join(rng.sample(LETTERS, rng.int(1, 26))) for _ in range(N)]
    targets = []
    for _ in range(N):
        base = starts[rng.int(0, N - 1)]
        extra = [c for c in LETTERS if c not in base]
        if extra and rng.int(0, 1) == 1:
            letters = list(base) + rng.sample(extra, 1)
        else:
            letters = rng.sample(LETTERS, rng.int(1, 26))
        rng.shuffle(letters)
        targets.append("".join(letters))
    return {"start_words": starts, "target_words": targets}


def full_alphabet(rng):
    # Start words each miss one letter, and every target uses all twenty-six letters, shuffled.
    starts = ["".join(rng.sample(LETTERS, 25)) for _ in range(N)]
    targets = []
    for _ in range(N):
        letters = list(LETTERS)
        rng.shuffle(letters)
        targets.append("".join(letters))
    return {"start_words": starts, "target_words": targets}


def same_words(rng):
    # Every start word is the same, and every target is that word with one letter added.
    return {"start_words": ["ab"] * N, "target_words": ["abc"] * N}
