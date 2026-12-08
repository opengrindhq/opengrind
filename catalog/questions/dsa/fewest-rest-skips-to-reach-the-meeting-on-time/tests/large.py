"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1_000


def random_roads(rng):
    return {
        "dist": [rng.int(1, 100_000) for _ in range(N)],
        "speed": rng.int(100, 300),
        "hours_before": rng.int(200_000, 300_000),
    }


def tiny_roads(rng):
    # Very fast travel: every road takes a sliver of an hour, so almost every rest must be skipped.
    return {
        "dist": [rng.int(1, 5) for _ in range(N)],
        "speed": rng.int(999_000, 1_000_000),
        "hours_before": rng.int(1, 3),
    }


def integer_roads(rng):
    # Every road takes a whole number of hours, so no rest ever costs time and skipping cannot help.
    return {"dist": [100_000] * N, "speed": 1, "hours_before": 10_000_000}
