"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LIMIT = 10**9


def big_repeats(rng):
    # 100,000 distinct target values, and an arr that picks from them again and again.
    target = rng.sample(range(1, LIMIT + 1), 100000)
    arr = [target[rng.int(0, 99999)] for _ in range(100000)]
    return {"target": target, "arr": arr}


def big_noise(rng):
    # A short target of distinct values inside an arr that is mostly unrelated numbers.
    target = rng.sample(range(1, LIMIT + 1), 1000)
    arr = [rng.int(1, LIMIT) for _ in range(100000)]
    return {"target": target, "arr": arr}


def big_reversed(rng):
    # Target counts up from 1, and arr lists the same values in reverse: only one can be kept.
    target = list(range(1, 100001))
    arr = list(range(100000, 0, -1))
    return {"target": target, "arr": arr}
