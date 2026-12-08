"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SYMBOLS = "ALP"


def random_record(rng):
    return {"s": "".join(SYMBOLS[rng.int(0, 2)] for _ in range(1000))}


def all_present_max(rng):
    return {"s": "P" * 1000}


def one_absence_max(rng):
    # A full-length record with one absence at the end: just under the limit, so the award is kept.
    return {"s": "P" * 999 + "A"}
