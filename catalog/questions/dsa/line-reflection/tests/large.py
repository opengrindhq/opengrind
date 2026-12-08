"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LIMIT = 100_000_000
HALF = 5_000


def _half(rng):
    return [[rng.int(0, LIMIT), rng.int(-LIMIT, LIMIT)] for _ in range(HALF)]


def mirrored(rng):
    # Each point and its mirror across x = 0, so the answer is yes.
    half = _half(rng)
    points = half + [[-x, y] for x, y in half]
    rng.shuffle(points)
    return {"points": points}


def near_mirrored(rng):
    # The same set, with one point moved up a step, so the mirror is missing.
    half = _half(rng)
    points = half + [[-x, y] for x, y in half]
    x, y = points[-1]
    points[-1] = [x, y + 1 if y < LIMIT else y - 1]
    rng.shuffle(points)
    return {"points": points}


def random_points(rng):
    return {"points": [[rng.int(-LIMIT, LIMIT), rng.int(-LIMIT, LIMIT)] for _ in range(10_000)]}
