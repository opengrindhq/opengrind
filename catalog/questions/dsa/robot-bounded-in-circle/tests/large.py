"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""

N = 100


def random_commands(rng):
    # A hundred random commands from G, L and R.
    return {"instructions": "".join("GLR"[rng.int(0, 2)] for _ in range(N))}


def long_walk_then_turn(rng):
    # Ninety-nine steps forward and a single left turn: the robot ends facing west.
    return {"instructions": "G" * 99 + "L"}


def repeated_block(rng):
    # A block that walks north and turns out and back, repeated to the full length of the string.
    return {"instructions": "GLRG" * 25}
