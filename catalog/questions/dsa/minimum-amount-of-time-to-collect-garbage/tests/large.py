"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

KINDS = "MPG"


def random_houses(rng):
    garbage = []
    for _ in range(100000):
        length = rng.int(1, 10)
        garbage.append("".join(KINDS[rng.int(0, 2)] for _ in range(length)))
    travel = [rng.int(1, 100) for _ in range(99999)]
    return {"garbage": garbage, "travel": travel}


def full_houses(rng):
    # Every house holds ten bags and every road takes the longest time allowed.
    return {"garbage": ["MPGMPGMPGM"] * 100000, "travel": [100] * 99999}


def bookends(rng):
    # Only the first and last houses hold glass and paper, so the trucks for those kinds drive the whole street.
    garbage = ["G"] + ["M"] * 99998 + ["P"]
    travel = [rng.int(1, 100) for _ in range(99999)]
    return {"garbage": garbage, "travel": travel}
