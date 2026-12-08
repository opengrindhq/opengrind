"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_run(rng):
    return {"nums": [rng.int(1, 100) for _ in range(100)], "threshold": rng.int(1, 100)}


def zigzag_cap(rng):
    # Numbers alternate 2 and 3, with a 100 every 23rd position that is over the cap of 99.
    nums = [(2 if i % 2 == 0 else 3) if i % 23 != 22 else 100 for i in range(100)]
    return {"nums": nums, "threshold": 99}


def all_hundred(rng):
    return {"nums": [100] * 100, "threshold": 100}
