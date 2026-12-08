"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_a(rng):
    # 2000 copies of one letter: the longest answer is seven letters, since 8 * 251 is more than 2000.
    return {"s": "a" * 2000, "k": 251}


def three_letters(rng):
    return {"s": "".join("abc"[rng.int(0, 2)] for _ in range(2000)), "k": rng.int(251, 700)}


def rare_letters(rng):
    # Twenty-six letters share 2000 positions, so no letter reaches 251 copies.
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(2000)), "k": 251}
