"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_letters(rng):
    # 100 letters chosen at random from all 26, with the number of pieces picked at random.
    letters = "abcdefghijklmnopqrstuvwxyz"
    s = "".join(letters[rng.int(0, 25)] for _ in range(100))
    return {"s": s, "k": rng.int(2, 50)}


def repeating_pair(rng):
    # The pattern ab repeated to the full length, cut into 10 pieces.
    return {"s": "ab" * 50, "k": 10}


def two_blocks(rng):
    # Fifty a's then fifty b's: most cuts land inside a block, and the boundary between the blocks matters.
    return {"s": "a" * 50 + "b" * 50, "k": 3}
