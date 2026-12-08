"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 250


def random_word(rng):
    letters = []
    for _ in range(N):
        letters.append(chr(97 + rng.int(0, 25)))
    return {"word": "".join(letters), "ch": chr(97 + rng.int(0, 25))}


def long_late_z(rng):
    # 249 a's, then one z at the very end, so the whole word is reversed.
    letters = []
    for _ in range(N - 1):
        letters.append("a")
    letters.append("z")
    return {"word": "".join(letters), "ch": "z"}


def long_no_hit(rng):
    # A long word that never contains the chosen letter, so it comes back unchanged.
    letters = []
    for _ in range(N):
        letters.append("m")
    return {"word": "".join(letters), "ch": "q"}
