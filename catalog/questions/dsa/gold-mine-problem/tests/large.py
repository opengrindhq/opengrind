N = 100
M = 100


def big_random(rng):
    return {"mine": [[rng.int(0, 100000) for _ in range(M)] for _ in range(N)]}


def big_full(rng):
    return {"mine": [[100000] * M for _ in range(N)]}


def big_tall(rng):
    # Gold is row number times column number, so the richest rows are at the bottom.
    return {"mine": [[(i * j) % 100001 for j in range(M)] for i in range(N)]}
