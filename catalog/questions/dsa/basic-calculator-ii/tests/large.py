"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 300000  # the longest allowed expression


def sum_chain(rng):
    # Digits joined by plus and minus, with multiplications and divisions by one mixed in. The total stays small.
    text = str(rng.int(0, 9))
    while True:
        kind = rng.int(0, 3)
        if kind == 0:
            piece = "+" + str(rng.int(0, 9))
        elif kind == 1:
            piece = "-" + str(rng.int(0, 9))
        elif kind == 2:
            piece = "*1"
        else:
            piece = "/1"
        if len(text) + len(piece) > LIMIT:
            return {"s": text}
        text += piece


def product_chain(rng):
    # Ones and zeros joined by times and plus, with random spaces around each operator.
    text = str(rng.int(0, 1))
    while True:
        op = "*" if rng.int(0, 1) else "+"
        piece = " " * rng.int(0, 2) + op + " " * rng.int(0, 2) + str(rng.int(0, 1))
        if len(text) + len(piece) > LIMIT:
            return {"s": text}
        text += piece
