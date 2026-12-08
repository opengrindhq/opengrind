"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
LOW = -2147483648
HIGH = 2147483647


def _distinct_neighbours(rng, n, low, high):
    # Draws values until no two neighbours are equal, as the statement requires.
    out = []
    for _ in range(n):
        v = rng.int(low, high)
        while out and v == out[-1]:
            v = rng.int(low, high)
        out.append(v)
    return out


def random_small(rng):
    return {"nums": _distinct_neighbours(rng, 20, -50, 50)}


def random_max(rng):
    return {"nums": _distinct_neighbours(rng, N, LOW, HIGH)}


def rising_max(rng):
    return {"nums": [i * 3 - 1500 for i in range(N)]}


def falling_max(rng):
    return {"nums": [1500 - i * 3 for i in range(N)]}


def zigzag_max(rng):
    # Low values at even positions and high values at odd positions: a peak roughly every other cell.
    return {"nums": [rng.int(0, 400) if i % 2 == 0 else rng.int(600, 1000) for i in range(N)]}
