"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _xs(rng):
    # Strictly increasing x values from -10^8, with gaps of 1..1,990: the last x stays below 10^8.
    xs, x = [], -100_000_000
    for _ in range(N):
        xs.append(x)
        x += rng.int(1, 1_990)
    return xs


def narrow_window(rng):
    xs = _xs(rng)
    points = [[x, rng.int(-100_000_000, 100_000_000)] for x in xs]
    return {"points": points, "k": rng.int(1, 3_000)}


def wide_window(rng):
    xs = _xs(rng)
    points = [[x, rng.int(-100_000_000, 100_000_000)] for x in xs]
    return {"points": points, "k": 200_000_000}


def falling_heights(rng):
    xs = _xs(rng)
    points = []
    for i, x in enumerate(xs):
        # Heights fall from 10^8 to about -10^8 across the list, with a little noise.
        y = 100_000_000 - (200_000_000 * i) // N - rng.int(0, 500)
        points.append([x, y])
    return {"points": points, "k": rng.int(500, 2_500)}
