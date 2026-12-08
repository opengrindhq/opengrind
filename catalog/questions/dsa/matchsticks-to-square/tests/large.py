"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def true_split(rng):
    # Four sides of one length S, each cut into pieces. The pieces are the sticks, so the answer is always true.
    side = rng.int(20_000_000, 100_000_000)
    sticks = []
    for pieces in (4, 4, 4, 3):
        cut = [rng.int(1, side // pieces) for _ in range(pieces - 1)]
        cut.append(side - sum(cut))
        sticks += cut
    rng.shuffle(sticks)
    return {"matchsticks": sticks}


def multiples_of_four(rng):
    # Every stick is a multiple of 4, so the total always divides into four sides. Usually no square.
    return {"matchsticks": [4 * rng.int(1, 25_000_000) for _ in range(15)]}
