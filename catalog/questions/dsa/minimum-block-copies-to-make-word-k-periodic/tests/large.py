"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_word(rng):
    # 100,000 random letters in blocks of 5: about 20,000 blocks, most of them different.
    return {"word": "".join(chr(97 + rng.int(0, 25)) for _ in range(100_000)), "k": 5}


def noisy_period(rng):
    # A 100-letter block repeated 1,000 times, with 300 blocks replaced by random ones.
    base = "".join(chr(97 + rng.int(0, 25)) for _ in range(100))
    blocks = [base] * 1000
    for _ in range(300):
        blocks[rng.int(0, 999)] = "".join(chr(97 + rng.int(0, 25)) for _ in range(100))
    return {"word": "".join(blocks), "k": 100}


def two_letters(rng):
    # Single-letter blocks over a two-letter alphabet: 100,000 blocks and many repeats.
    return {"word": "".join("ab"[rng.int(0, 1)] for _ in range(100_000)), "k": 1}
