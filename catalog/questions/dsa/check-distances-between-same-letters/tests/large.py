"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = [chr(97 + i) for i in range(26)]


def _arrange(rng):
    # Every letter twice, in a random order: 52 characters, the limit.
    letters = LETTERS * 2
    rng.shuffle(letters)
    return "".join(letters)


def _gaps(s):
    # The distance list that makes this string well-spaced.
    first = [-1] * 26
    distance = [0] * 26
    for i, ch in enumerate(s):
        k = ord(ch) - 97
        if first[k] == -1:
            first[k] = i
        else:
            distance[k] = i - first[k] - 1
    return distance


def spaced_true(rng):
    s = _arrange(rng)
    return {"s": s, "distance": _gaps(s)}


def spaced_one_off(rng):
    # The right spacing except one letter asks for a different count.
    s = _arrange(rng)
    distance = _gaps(s)
    k = rng.int(0, 25)
    distance[k] = distance[k] + 1 if distance[k] < 50 else 49
    return {"s": s, "distance": distance}


def random_distances(rng):
    s = _arrange(rng)
    return {"s": s, "distance": [rng.int(0, 50) for _ in range(26)]}
