"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _squares():
    return [[x, y] for x in range(8) for y in range(8)]


def full_board(rng):
    # Every square but the king's is taken by a queen: 63 queens, the most the statement allows.
    squares = _squares()
    king = squares.pop(rng.int(0, 63))
    rng.shuffle(squares)
    return {"queens": squares, "king": king}


def forty_scattered(rng):
    squares = _squares()
    king = squares.pop(rng.int(0, 63))
    return {"queens": rng.sample(squares, 40), "king": king}
