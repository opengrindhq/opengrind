"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def equal_pieces(rng):
    # 1,000 single letters on one side; the same letters joined into one piece on the other.
    letters = ["abcdefghijklmnopqrstuvwxyz"[rng.int(0, 25)] for _ in range(1000)]
    return {"word1": letters, "word2": ["".join(letters)]}


def mismatched_pieces(rng):
    # Pieces of three letters, plus one piece for the last letter; one letter of the joined text is changed.
    s = "".join(["abcdefghijklmnopqrstuvwxyz"[rng.int(0, 25)] for _ in range(1000)])
    pieces = [s[i:i + 3] for i in range(0, 999, 3)] + [s[999:]]
    changed = "b" if s[500] == "a" else "a"
    return {"word1": pieces, "word2": [s[:500] + changed + s[501:]]}
