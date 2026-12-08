"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def _pairs(rng, count, first, second):
    """count different [a, b] pairs, a drawn from the range `first` and b from the range `second`."""
    seen, out = set(), []
    while len(out) < count:
        pair = (rng.int(first[0], first[1]), rng.int(second[0], second[1]))
        if pair not in seen:
            seen.add(pair)
            out.append([pair[0], pair[1]])
    return out


def full_random(rng):
    return {
        "rectangles": _pairs(rng, N, (1, 1_000_000_000), (1, 100)),
        "points": _pairs(rng, N, (1, 1_000_000_000), (1, 100)),
    }


def tall_rectangles(rng):
    # Every rectangle is 100 tall, so only the length decides which points a rectangle takes in.
    return {
        "rectangles": _pairs(rng, N, (1, 1_000_000_000), (100, 100)),
        "points": _pairs(rng, N, (1, 1_000_000_000), (1, 100)),
    }


def wide_points(rng):
    # Points far to the right, close to the largest lengths.
    return {
        "rectangles": _pairs(rng, N, (1, 1_000_000_000), (1, 100)),
        "points": _pairs(rng, N, (999_000_000, 1_000_000_000), (1, 100)),
    }
