"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_mixed(rng):
    # Each letter is random, and its case is random too.
    letters = []
    for _ in range(N):
        base = rng.int(0, 25)
        letters.append(chr(97 + base) if rng.int(0, 1) else chr(65 + base))
    return {"word": "".join(letters)}


def split_cases(rng):
    # Lowercase letters come only from a to m, and uppercase letters only from n to z, so no letter is special.
    letters = [chr(97 + rng.int(0, 12)) for _ in range(N // 2)] + [chr(65 + rng.int(13, 25)) for _ in range(N // 2)]
    rng.shuffle(letters)
    return {"word": "".join(letters)}
