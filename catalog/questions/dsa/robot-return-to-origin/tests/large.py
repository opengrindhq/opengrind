"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def balanced_walk(rng):
    # 5,000 of each direction in random order: always back at the origin.
    moves = list("U" * 5000 + "D" * 5000 + "L" * 5000 + "R" * 5000)
    rng.shuffle(moves)
    return {"moves": "".join(moves)}


def nearly_balanced(rng):
    # One extra left and one fewer right: the robot ends one step short of the origin.
    moves = list("U" * 5000 + "D" * 5000 + "L" * 5001 + "R" * 4999)
    rng.shuffle(moves)
    return {"moves": "".join(moves)}


def random_walk(rng):
    return {"moves": "".join("UDLR"[rng.int(0, 3)] for _ in range(20_000))}
