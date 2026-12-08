"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def all_odd_full(rng):
    # Only odd numbers, the full 100 entries: no pair can give an even OR.
    return {"nums": [2 * rng.int(0, 49) + 1 for _ in range(N)]}


def one_even_full(rng):
    # 99 odd numbers and a single even one at a random place: still one even is not enough.
    nums = [2 * rng.int(0, 49) + 1 for _ in range(N - 1)]
    nums.insert(rng.int(0, N - 1), 2 * rng.int(1, 50))
    return {"nums": nums}


def random_full(rng):
    return {"nums": [rng.int(1, 100) for _ in range(N)]}
