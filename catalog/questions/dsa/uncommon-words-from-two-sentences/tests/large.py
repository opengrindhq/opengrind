"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
PAIRS = [LETTERS[i // 26] + LETTERS[i % 26] for i in range(676)]
VOCAB = ["ab", "cd", "ef", "gh", "ij", "kl", "mn"]


def full_length_a(rng):
    # One hundred single-letter words: the longest sentence the limits allow.
    return {"s1": " ".join(["a"] * 100), "s2": "b"}


def random_small_vocab(rng):
    # Seven words only, so most words repeat and few are uncommon.
    s1 = " ".join(VOCAB[rng.int(0, 6)] for _ in range(rng.int(60, 66)))
    s2 = " ".join(VOCAB[rng.int(0, 6)] for _ in range(rng.int(60, 66)))
    return {"s1": s1, "s2": s2}


def distinct_pairs(rng):
    # Sixty-six different two-letter words per sentence, drawn from 676 possibilities.
    s1 = " ".join(rng.sample(PAIRS, 66))
    s2 = " ".join(rng.sample(PAIRS, 66))
    return {"s1": s1, "s2": s2}
