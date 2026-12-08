"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def _queries(rng):
    return [[rng.int(1, N), rng.int(1, 100)] for _ in range(N)]


def random_digits(rng):
    nums = ["".join(str(rng.int(0, 9)) for _ in range(100)) for _ in range(N)]
    return {"nums": nums, "queries": _queries(rng)}


def binary_digits(rng):
    # Only 0 and 1, so the trimmed values tie over and over.
    nums = ["".join(str(rng.int(0, 1)) for _ in range(100)) for _ in range(N)]
    return {"nums": nums, "queries": _queries(rng)}


def nines(rng):
    # Mostly nines, with the odd zero, so the values sit near the top of the range.
    nums = ["".join("0" if rng.int(0, 40) == 0 else "9" for _ in range(100)) for _ in range(N)]
    return {"nums": nums, "queries": _queries(rng)}
