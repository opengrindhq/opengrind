"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LOWER = "abcdefghijklmnopqrstuvwxyz"
UPPER = LOWER.upper()


def random_letters(rng):
    # 1000 random letters, lowercase or uppercase.
    letters = LOWER + UPPER
    return {"s": "".join(letters[rng.int(0, 51)] for _ in range(1000))}


def lowercase_only(rng):
    # 1000 lowercase letters: no letter appears in both forms.
    return {"s": "".join(LOWER[rng.int(0, 25)] for _ in range(1000))}


def late_pair(rng):
    # Lowercase letters a to y, with a Z and a z in the middle. The answer is Z, the greatest letter.
    chars = [LOWER[rng.int(0, 24)] for _ in range(1000)]
    chars[500] = "Z"
    chars[501] = "z"
    return {"s": "".join(chars)}
