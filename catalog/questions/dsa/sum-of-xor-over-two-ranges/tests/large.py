# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_ranges(rng):
    # Two wide random ranges, each holding thousands of values, so millions of pairs are compared.
    a = rng.int(1, 2500)
    b = rng.int(4000, 5000)
    c = rng.int(1, 2500)
    d = rng.int(4000, 5000)
    return {"a": a, "b": b, "c": c, "d": d}


def near_max_ranges(rng):
    # Both ranges start near 1 and end near 5000.
    a = rng.int(1, 50)
    b = rng.int(4950, 5000)
    c = rng.int(1, 50)
    d = rng.int(4950, 5000)
    return {"a": a, "b": b, "c": c, "d": d}


def full_ranges(rng):
    # The largest input: both ranges cover every value from 1 to 5000.
    return {"a": 1, "b": 5000, "c": 1, "d": 5000}
