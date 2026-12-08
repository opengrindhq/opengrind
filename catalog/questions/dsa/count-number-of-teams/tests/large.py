"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_ratings(rng):
    return {"rating": rng.sample(range(1, 100_001), N)}


def rising_ratings(rng):
    return {"rating": sorted(rng.sample(range(1, 100_001), N))}


def zigzag_ratings(rng):
    # Alternate between the lowest and highest ratings, moving inward, so the line swings up and down.
    values = sorted(rng.sample(range(1, 100_001), N))
    order = []
    lo, hi = 0, N - 1
    while lo <= hi:
        order.append(values[lo])
        lo += 1
        if lo <= hi:
            order.append(values[hi])
            hi -= 1
    return {"rating": order}
