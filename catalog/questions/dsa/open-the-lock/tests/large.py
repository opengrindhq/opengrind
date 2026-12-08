"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

TARGET = "5555"
FENCE = ["4555", "6555", "5455", "5655", "5545", "5565", "5554", "5556"]  # the eight codes one turn from TARGET


def _code(x):
    return f"{x:04d}"


def random_dead_ends(rng):
    pool = [_code(x) for x in range(10_000) if _code(x) not in ("0000", TARGET)]
    return {"deadends": rng.sample(pool, 500), "target": TARGET}


def walled_large(rng):
    keep_out = set(FENCE) | {"0000", TARGET}
    pool = [_code(x) for x in range(10_000) if _code(x) not in keep_out]
    return {"deadends": FENCE + rng.sample(pool, 492), "target": TARGET}


def first_digit_five(rng):
    return {"deadends": [f"5{a}{b}{c}" for a in range(10) for b in range(10) for c in range(5)], "target": TARGET}
