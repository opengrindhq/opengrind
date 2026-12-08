"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def _digits(rng, length):
    # A digit string with no leading zero, except the single number 0.
    if length == 1:
        return str(rng.int(0, 9))
    return str(rng.int(1, 9)) + "".join(str(rng.int(0, 9)) for _ in range(length - 1))


def random_numbers(rng):
    nums = [_digits(rng, rng.int(1, 100)) for _ in range(N)]
    return {"nums": nums, "k": rng.int(1, N)}


def long_same_length(rng):
    # Every number has the largest allowed length, so the text itself decides the order.
    nums = [_digits(rng, 100) for _ in range(N)]
    return {"nums": nums, "k": 5_000}


def repeated_pool(rng):
    # Many repeats: the answer depends on counting copies, not just on which values exist.
    pool = [_digits(rng, rng.int(1, 100)) for _ in range(50)]
    return {"nums": [pool[rng.int(0, 49)] for _ in range(N)], "k": rng.int(1, N)}
