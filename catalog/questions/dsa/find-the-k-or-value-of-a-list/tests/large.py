"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 2147483647  # 2^31 - 1, the largest value allowed


def random_full(rng):
    return {"nums": [rng.int(0, LIMIT) for _ in range(50)], "k": rng.int(1, 50)}


def all_max(rng):
    return {"nums": [LIMIT] * 50, "k": 50}


def staircase_bits(rng):
    # Each number is one bit, cycling through bits 0 to 30. With k at 2, bits 0 to 18 appear twice.
    return {"nums": [1 << (i % 31) for i in range(50)], "k": 2}
