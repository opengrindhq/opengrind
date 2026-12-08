"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_hundred(rng):
    arr = list(range(1, N + 1))
    rng.shuffle(arr)
    return {"arr": arr}


def reversed_hundred(rng):
    return {"arr": list(range(N, 0, -1))}


def nearly_sorted_hundred(rng):
    # Start in order and swap a few pairs of plates, so most plates are already where they belong.
    arr = list(range(1, N + 1))
    for _ in range(6):
        i, j = rng.int(0, N - 1), rng.int(0, N - 1)
        arr[i], arr[j] = arr[j], arr[i]
    return {"arr": arr}
