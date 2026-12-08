"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here. Picks are checked by
tests/checker.py, which does not need an expected output."""

CELL = 2 * 10**8


def _picks(rects, count):
    return {"calls": ["Solution"] + ["pick"] * count, "inputs": [[rects]] + [[] for _ in range(count)]}


def perimeter_trap(rng):
    # A block of 4 points and a block of 9 points. With the top and right edges the shares are 4 to 9;
    # without them they would be 1 to 4, so a picker that drops the edges gives the small block too few picks.
    return _picks([[0, 0, 1, 1], [5, 5, 7, 7]], 3000)


def lopsided(rng):
    # One huge block and one 2 by 2 block. A fair picker almost never lands in the small one.
    big = [-1000 + rng.int(0, 5), -1000, 1000, 1000 - rng.int(0, 5)]
    return _picks([big, [5000, 5000, 5001, 5001]], 3000)


def big_random(rng):
    # 100 blocks on a grid, each a random size up to 2000 by 2000, with no two touching.
    rects = []
    for i in range(100):
        col, row = i % 10, i // 10
        a = -10**9 + col * CELL + rng.int(0, 1000)
        b = -10**9 + row * CELL + rng.int(0, 1000)
        rects.append([a, b, a + rng.int(1, 2000), b + rng.int(1, 2000)])
    return _picks(rects, 10000)


def edge_rects(rng):
    # Blocks at the two far corners of the coordinate range, with 98 more on a grid in between.
    rects = [[-10**9, -10**9, -10**9 + 2000, -10**9 + 2000]]
    for i in range(98):
        col, row = i % 10, i // 10
        a = -10**9 + 10_000 + col * CELL + rng.int(0, 1000)
        b = -10**9 + 10_000 + row * CELL + rng.int(0, 1000)
        rects.append([a, b, a + rng.int(1, 2000), b + rng.int(1, 2000)])
    rects.append([10**9 - 2000, 10**9 - 2000, 10**9, 10**9])
    return _picks(rects, 10000)
