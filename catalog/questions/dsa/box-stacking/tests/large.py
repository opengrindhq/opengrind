"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 200


def _distinct_boxes(rng, n, lo, hi):
    seen = set()
    height, width, length = [], [], []
    while len(height) < n:
        a = rng.int(lo, hi)
        b = rng.int(lo, hi)
        c = rng.int(lo, hi)
        key = tuple(sorted((a, b, c)))
        if key in seen:
            continue
        seen.add(key)
        height.append(a)
        width.append(b)
        length.append(c)
    return {"height": height, "width": width, "length": length}


def random_boxes(rng):
    return _distinct_boxes(rng, N, 1, 10_000)


def rising_cubes(rng):
    sides = [50 * i + 1 for i in range(N)]
    return {"height": sides, "width": list(sides), "length": list(sides)}


def limit_row(rng):
    # Every box is 10,000 tall, and the other two sides step down together, so no two boxes match.
    return {"height": [10_000] * N, "width": [10_000 - i for i in range(N)], "length": [9_999 - i for i in range(N)]}
