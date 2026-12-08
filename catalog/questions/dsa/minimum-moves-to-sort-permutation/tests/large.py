"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_big(rng):
    arr = list(range(1, N + 1))
    rng.shuffle(arr)
    return {"arr": arr}


def reversed_big(rng):
    return {"arr": list(range(N, 0, -1))}


def block_moved(rng):
    half = N // 2
    return {"arr": list(range(half + 1, N + 1)) + list(range(1, half + 1))}
