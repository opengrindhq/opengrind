"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SQUARES = [(r, c) for r in range(3) for c in range(3)]
LINES = (
    [[(r, c) for c in range(3)] for r in range(3)]
    + [[(r, c) for r in range(3)] for c in range(3)]
    + [[(k, k) for k in range(3)], [(k, 2 - k) for k in range(3)]]
)


def random_game(rng):
    # Shuffle the squares and play them in that order. Stop at the first win, as a real game would.
    order = list(SQUARES)
    rng.shuffle(order)
    moves = []
    owner = {}
    for i, square in enumerate(order):
        moves.append([square[0], square[1]])
        owner[square] = i % 2
        if any(all(owner.get(cell) == i % 2 for cell in line) for line in LINES):
            break
    return {"moves": moves}
