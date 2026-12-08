"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_courses(rng):
    # Durations and last days spread over the whole range, so most courses can't all be taken.
    return {"courses": [[rng.int(1, 10_000), rng.int(1, 10_000)] for _ in range(N)]}


def tight_courses(rng):
    # Short courses with late last days: most of them fit, so the answer is large.
    return {"courses": [[rng.int(1, 20), rng.int(1, 10_000)] for _ in range(N)]}


def same_deadline(rng):
    # Every course is due on the last possible day, and the durations vary.
    return {"courses": [[rng.int(1, 10_000), 10_000] for _ in range(N)]}
