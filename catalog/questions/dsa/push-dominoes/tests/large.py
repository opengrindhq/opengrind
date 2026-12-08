"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def wide_open(rng):
    # One R at the start and one L at the end, with standing dominoes between them.
    return {"dominoes": "R" + "." * (N - 2) + "L"}


def random_line(rng):
    chars = []
    for _ in range(N):
        pick = rng.int(0, 2)
        if pick == 0:
            chars.append("L")
        elif pick == 1:
            chars.append("R")
        else:
            chars.append(".")
    return {"dominoes": "".join(chars)}


def two_blocks(rng):
    # A block of R, two standing dominoes in the middle, then a block of L.
    return {"dominoes": "R" * 49_999 + ".." + "L" * 49_999}
