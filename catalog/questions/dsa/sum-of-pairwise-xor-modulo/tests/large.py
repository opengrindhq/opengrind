N = 100_000


def wide_random(rng):
    return {"arr1": [rng.int(0, 1_000_000_000) for _ in range(N)], "arr2": [rng.int(0, 1_000_000_000) for _ in range(N)]}


def full_row(rng):
    return {"arr1": [1_000_000_000] * N, "arr2": [0] * N}


def ramp(rng):
    return {"arr1": [i * 10_000 for i in range(N)], "arr2": [(N - 1 - i) * 10_000 for i in range(N)]}


def random_small(rng):
    n = rng.int(3, 8)
    return {"arr1": [rng.int(0, 100) for _ in range(n)], "arr2": [rng.int(0, 100) for _ in range(n)]}


def random_medium(rng):
    n = rng.int(400, 600)
    return {"arr1": [rng.int(0, 1_000_000_000) for _ in range(n)], "arr2": [rng.int(0, 1_000_000_000) for _ in range(n)]}
