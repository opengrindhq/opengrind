"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_ones(rng):
    return {"s": "1" * 100}


def alternating(rng):
    return {"s": "10" * 50}


def one_then_zeros(rng):
    return {"s": "1" + "0" * 99}


def one_run_long(rng):
    k = rng.int(2, 98)
    return {"s": "1" * k + "0" * (100 - k)}


def split_long(rng):
    a = rng.int(1, 98)
    b = 99 - a
    return {"s": "1" * a + "0" + "1" * b}


def random_long(rng):
    return {"s": "1" + "".join(str(rng.int(0, 1)) for _ in range(99))}
