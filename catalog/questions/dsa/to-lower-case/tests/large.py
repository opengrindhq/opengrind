"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def upper_run(rng):
    # Only capital letters, at the length limit.
    return {"s": "".join(chr(rng.int(65, 90)) for _ in range(N))}


def printable_mix(rng):
    # Any printable ASCII character, at the length limit.
    return {"s": "".join(chr(rng.int(32, 126)) for _ in range(N))}
