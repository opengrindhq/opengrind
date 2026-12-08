"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30


def dense_thirty(rng):
    # Both pictures about half black, so many slides line up a good number of cells.
    img1 = [[rng.int(0, 1) for _ in range(N)] for _ in range(N)]
    img2 = [[rng.int(0, 1) for _ in range(N)] for _ in range(N)]
    return {"img1": img1, "img2": img2}


def shifted_copy(rng):
    # The first picture is copied into the second one moved four rows down and three columns left,
    # then a few stray black cells are added. The best slide undoes the move.
    img1 = [[1 if rng.int(0, 2) == 0 else 0 for _ in range(N)] for _ in range(N)]
    img2 = [[1 if rng.int(0, 9) == 0 else 0 for _ in range(N)] for _ in range(N)]
    for r in range(N):
        for c in range(N):
            if img1[r][c] and r + 4 < N and c - 3 >= 0:
                img2[r + 4][c - 3] = 1
    return {"img1": img1, "img2": img2}


def sparse_thirty(rng):
    # Only about one cell in twelve is black in each picture, so most slides overlap very little.
    img1 = [[1 if rng.int(0, 11) == 0 else 0 for _ in range(N)] for _ in range(N)]
    img2 = [[1 if rng.int(0, 11) == 0 else 0 for _ in range(N)] for _ in range(N)]
    return {"img1": img1, "img2": img2}
