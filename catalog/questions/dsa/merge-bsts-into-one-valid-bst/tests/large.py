"""Generators for the random and large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
A path of values is cut into pieces: each piece is one value with its next value as its only child."""


def path_pieces(values):
    # Piece k is the value values[k] with values[k + 1] hanging on the side the order requires.
    pieces = []
    for a, b in zip(values, values[1:]):
        pieces.append([a, b] if b < a else [a, None, b])
    return pieces


def random_small(rng):
    # A path of 3 to 6 values in random order: whether the merge is a valid tree depends on the order.
    values = rng.sample(list(range(1, 31)), rng.int(3, 6))
    pieces = path_pieces(values)
    rng.shuffle(pieces)
    return {"trees": pieces}


def chain_max(rng):
    # A rising path of 50,000 values, every piece in a random order.
    pieces = path_pieces(list(range(1, 50001)))
    rng.shuffle(pieces)
    return {"trees": pieces}


def chain_ordered(rng):
    # The same rising path, pieces in order: the deepest answer.
    return {"trees": path_pieces(list(range(1, 50001)))}
