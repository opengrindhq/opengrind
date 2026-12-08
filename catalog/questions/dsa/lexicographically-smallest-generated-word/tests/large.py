"""Generators for the random and large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""

def small_word(rng):
    n = rng.int(1, 6)
    m = rng.int(1, 3)
    str1 = "".join("T" if rng.int(0, 2) == 0 else "F" for _ in range(n))
    str2 = "".join("ab"[rng.int(0, 1)] for _ in range(m))
    return {"str1": str1, "str2": str2}


def big_all_false(rng):
    # Every window must avoid the pattern, and the pattern is a run of a's, so every window needs a change.
    return {"str1": "F" * 10_000, "str2": "a" * 500}


def big_spaced_true(rng):
    # Clues spread at least 500 apart, so no two T windows overlap; the other windows must avoid str2.
    n, m = 10_000, 500
    str1 = ["F"] * n
    i = rng.int(0, 299)
    while i < n:
        str1[i] = "T"
        i += 700 + rng.int(0, 299)
    str2 = "".join("ab"[rng.int(0, 1)] for _ in range(m))
    return {"str1": "".join(str1), "str2": str2}


def big_blocks(rng):
    # One T clue in each block of 600 positions, placed in the first 100 of its block, so two clues are
    # at least 501 apart and their windows never overlap. The pattern is random over three letters.
    n, m = 10_000, 500
    str1 = []
    while len(str1) < n:
        at = rng.int(0, 99)
        block = ["F"] * 600
        block[at] = "T"
        str1.extend(block)
    str1 = "".join(str1[:n])
    str2 = "".join("abc"[rng.int(0, 2)] for _ in range(m))
    return {"str1": str1, "str2": str2}
