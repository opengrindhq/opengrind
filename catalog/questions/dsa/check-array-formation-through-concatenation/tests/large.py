"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def large_singles(rng):
    # Every piece is one number, in a random order: the array is rebuilt by placing the pieces one by one.
    arr = list(range(1, N + 1))
    rng.shuffle(arr)
    pieces = [[v] for v in arr]
    rng.shuffle(pieces)
    return {"arr": arr, "pieces": pieces}


def large_split(rng):
    # The array is cut into short runs of random length, and the runs are shuffled.
    arr = list(range(1, N + 1))
    rng.shuffle(arr)
    pieces = []
    start = 0
    while start < N:
        size = rng.int(1, min(12, N - start))
        pieces.append(arr[start:start + size])
        start += size
    rng.shuffle(pieces)
    return {"arr": arr, "pieces": pieces}


def large_reversed(rng):
    # One piece holding the array backwards: the numbers are all there, but in the wrong order.
    arr = list(range(1, N + 1))
    rng.shuffle(arr)
    return {"arr": arr, "pieces": [list(reversed(arr))]}
