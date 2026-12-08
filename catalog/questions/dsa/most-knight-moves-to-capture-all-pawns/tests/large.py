"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def scattered_pawns(rng):
    cells = [[x, y] for x in range(50) for y in range(50)]
    picked = rng.sample(cells, 16)
    return {"kx": picked[0][0], "ky": picked[0][1], "positions": picked[1:]}


def far_corner_pawns(rng):
    # The knight starts near the origin; the pawns sit in the far corner, with one on the last cell.
    corner = [[x, y] for x in range(40, 50) for y in range(40, 50) if (x, y) != (49, 49)]
    return {
        "kx": rng.int(0, 9),
        "ky": rng.int(0, 9),
        "positions": rng.sample(corner, 14) + [[49, 49]],
    }


def dense_block_pawns(rng):
    # Fifteen of the sixteen cells in one small block, with the knight a few moves away.
    block = [[x, y] for x in range(20, 24) for y in range(20, 24)]
    return {"kx": 30, "ky": 30, "positions": rng.sample(block, 15)}
