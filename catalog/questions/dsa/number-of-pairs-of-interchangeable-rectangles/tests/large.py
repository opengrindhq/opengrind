"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_rects(rng):
    return {"rectangles": [[rng.int(1, 100_000), rng.int(1, 100_000)] for _ in range(N)]}


def few_ratios(rng):
    # Every rectangle has ratio 1 to 2, so almost every pair counts.
    return {"rectangles": [[k, 2 * k] for k in [rng.int(1, 50_000) for _ in range(N)]]}


def all_squares(rng):
    # Every rectangle is the same square, so every pair counts and the answer is past 32 bits.
    return {"rectangles": [[100_000, 100_000] for _ in range(N)]}
