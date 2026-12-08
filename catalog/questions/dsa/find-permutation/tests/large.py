"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LENGTH = 100_000


def random_signs(rng):
    # A random mix of rises and falls, so runs of falls stay short.
    chars = []
    for _ in range(LENGTH):
        if rng.int(0, 1) == 0:
            chars.append("I")
        else:
            chars.append("D")
    return {"s": "".join(chars)}


def all_down(rng):
    # Every neighbour falls, so no number is written out until the very end.
    chars = []
    for _ in range(LENGTH):
        chars.append("D")
    return {"s": "".join(chars)}


def all_up(rng):
    # Every neighbour rises, so each number is written out as soon as it is read.
    chars = []
    for _ in range(LENGTH):
        chars.append("I")
    return {"s": "".join(chars)}


def random_signs_small(rng):
    # Fifteen random characters, short enough to check by hand.
    chars = []
    for _ in range(15):
        if rng.int(0, 1) == 0:
            chars.append("I")
        else:
            chars.append("D")
    return {"s": "".join(chars)}
