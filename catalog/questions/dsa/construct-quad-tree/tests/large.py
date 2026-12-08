"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_64(rng):
    return {"grid": [[rng.int(0, 1) for _ in range(64)] for _ in range(64)]}


def random_16(rng):
    return {"grid": [[rng.int(0, 1) for _ in range(16)] for _ in range(16)]}


def blocky_64(rng):
    # 8 by 8 blocks; two thirds of them are uniform, the rest hold random values.
    grid = [[0] * 64 for _ in range(64)]
    for bi in range(8):
        for bj in range(8):
            uniform = rng.int(0, 2) > 0
            value = rng.int(0, 1)
            for i in range(8 * bi, 8 * bi + 8):
                for j in range(8 * bj, 8 * bj + 8):
                    grid[i][j] = value if uniform else rng.int(0, 1)
    return {"grid": grid}
