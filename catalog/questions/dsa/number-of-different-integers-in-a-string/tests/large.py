"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHABET = "0123456789abcdefghijklmnopqrstuvwxyz"


def random_word(rng):
    # 1,000 characters, each a digit or a letter, so the word is at the length limit.
    return {"word": "".join(ALPHABET[rng.int(0, len(ALPHABET) - 1)] for _ in range(1000))}


def distinct_runs(rng):
    # Many runs of digits, each a different number from a large range, separated by letters.
    parts = []
    length = 0
    while True:
        piece = str(rng.int(1, 1_000_000)) + "a"
        if length + len(piece) > 1000:
            break
        parts.append(piece)
        length += len(piece)
    return {"word": "".join(parts)}
