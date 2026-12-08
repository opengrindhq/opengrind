"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_random(rng):
    # The largest sizes the limits allow: 9 slots and 18 numbers, each from 1 to 15.
    return {"nums": [rng.int(1, 15) for _ in range(18)], "num_slots": 9}
