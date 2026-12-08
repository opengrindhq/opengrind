"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def wide_random(rng):
    # 100,000 sorted numbers below 2 to the power 20, the widest the limits allow.
    values = [rng.int(0, 1_048_575) for _ in range(100_000)]
    values.sort()
    return {"nums": values, "maximum_bit": 20}


def narrow_random(rng):
    # 100,000 sorted numbers below 2 to the power 12, many repeats, and a shorter mask.
    values = [rng.int(0, 4_095) for _ in range(100_000)]
    values.sort()
    return {"nums": values, "maximum_bit": 12}
