"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def full_farm(rng):
    # The whole 300 by 300 grid is one group: the largest grid, and the answer is a single group.
    return {"land": [[1] * 300 for _ in range(300)]}


def random_farms(rng):
    # Up to 400 random rectangles, each kept clear of every other group by a one-cell margin.
    m = n = 300
    land = [[0] * n for _ in range(m)]
    for _ in range(400):
        r1 = rng.int(0, m - 1)
        c1 = rng.int(0, n - 1)
        r2 = min(m - 1, r1 + rng.int(0, 20))
        c2 = min(n - 1, c1 + rng.int(0, 20))
        clear = True
        for r in range(max(0, r1 - 1), min(m, r2 + 2)):
            for c in range(max(0, c1 - 1), min(n, c2 + 2)):
                if land[r][c]:
                    clear = False
        if clear:
            for r in range(r1, r2 + 1):
                for c in range(c1, c2 + 1):
                    land[r][c] = 1
    return {"land": land}
