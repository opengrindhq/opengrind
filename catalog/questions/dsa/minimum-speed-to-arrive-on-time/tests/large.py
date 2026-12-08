"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_rides(rng):
    # Hours have two decimals, as the statement allows.
    return {"dist": [rng.int(1, 100_000) for _ in range(N)], "hour": rng.int(12_000_000, 20_000_000) / 100}


def equal_long(rng):
    # Every ride is as long as allowed and the hours just cover the whole chain at the top speed.
    return {"dist": [100_000] * N, "hour": 100_000.0}


def tight_long(rng):
    # The first 99,999 rides each use a whole hour, and the last ride adds more, so 99,999 hours are never enough.
    return {"dist": [100_000] * N, "hour": 99_999.0}


def huge_hour(rng):
    return {"dist": [rng.int(1, 100_000) for _ in range(N)], "hour": 1_000_000_000.0}
