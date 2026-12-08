"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_two_brick_rows(rng):
    # 10,000 rows of two bricks each, every row 10,000 wide: 20,000 bricks, the most allowed.
    wall = []
    for _ in range(10_000):
        a = rng.int(1, 9_999)
        wall.append([a, 10_000 - a])
    return {"wall": wall}


def aligned_two_brick_rows(rng):
    # Same shape as above, but the first brick is always 2,500, 5,000 or 7,500 wide.
    wall = []
    for _ in range(10_000):
        a = 2_500 * rng.int(1, 3)
        wall.append([a, 10_000 - a])
    return {"wall": wall}


def wide_two_brick_rows(rng):
    # Rows about 2^31 wide, so the join positions are large numbers.
    total = 2_147_483_647
    wall = []
    for _ in range(10_000):
        a = rng.int(1, total - 1)
        wall.append([a, total - a])
    return {"wall": wall}
