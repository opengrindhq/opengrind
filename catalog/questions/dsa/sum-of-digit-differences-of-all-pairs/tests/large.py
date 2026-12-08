"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_nine_digit(rng):
    return {"nums": [rng.int(100_000_000, 999_999_999) for _ in range(N)]}


def descending_nine_digit(rng):
    return {"nums": [999_999_999 - i for i in range(N)]}


def all_equal(rng):
    return {"nums": [123_456_789] * N}
