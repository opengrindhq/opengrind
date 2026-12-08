"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200
MAX = 10**9


def random_wide(rng):
    rects = []
    for _ in range(N):
        x1 = rng.int(0, MAX - 1)
        x2 = rng.int(x1 + 1, MAX)
        y1 = rng.int(0, MAX - 1)
        y2 = rng.int(y1 + 1, MAX)
        rects.append([x1, y1, x2, y2])
    return {"rectangles": rects}


def random_dense(rng):
    # Every edge lies in a small box, so most strips are covered by many rectangles at once.
    rects = []
    for _ in range(N):
        x1 = rng.int(0, 9_999)
        x2 = rng.int(x1 + 1, 10_000)
        y1 = rng.int(0, 9_999)
        y2 = rng.int(y1 + 1, 10_000)
        rects.append([x1, y1, x2, y2])
    return {"rectangles": rects}


def copies_full(rng):
    # 200 copies of the largest rectangle: the areas add up to 200 * 10^18, far past 64 bits.
    return {"rectangles": [[0, 0, MAX, MAX] for _ in range(N)]}
