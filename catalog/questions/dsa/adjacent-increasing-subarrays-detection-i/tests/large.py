"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_row(rng):
    nums = [rng.int(-1000, 1000) for _ in range(N)]
    return {"nums": nums, "k": rng.int(1, N // 2)}


def rising_row(rng):
    # 100 values climbing in steps of about 20, from -1000 up to 1000.
    return {"nums": [-1000 + (i * 2000) // 99 for i in range(N)], "k": 50}


def falling_row(rng):
    # The same climb, reversed: no window of 50 can rise.
    return {"nums": [1000 - (i * 2000) // 99 for i in range(N)], "k": 50}
