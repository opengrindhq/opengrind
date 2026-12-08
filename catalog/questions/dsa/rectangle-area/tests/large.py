"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _corners(rng):
    # Two random corners in range, put in order so the first is bottom-left and the second top-right.
    x1, x2 = rng.int(-10_000, 10_000), rng.int(-10_000, 10_000)
    y1, y2 = rng.int(-10_000, 10_000), rng.int(-10_000, 10_000)
    return min(x1, x2), min(y1, y2), max(x1, x2), max(y1, y2)


def random_pair(rng):
    a = _corners(rng)
    b = _corners(rng)
    return {"ax1": a[0], "ay1": a[1], "ax2": a[2], "ay2": a[3],
            "bx1": b[0], "by1": b[1], "bx2": b[2], "by2": b[3]}
