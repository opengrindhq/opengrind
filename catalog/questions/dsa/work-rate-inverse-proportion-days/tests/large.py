"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def large_random(rng):
    return {"workers_before": rng.int(1, 10_000), "days_before": rng.int(1, 10_000), "workers_after": rng.int(1, 10_000)}


def large_max(rng):
    return {"workers_before": 10_000, "days_before": 10_000, "workers_after": 9_973}


def large_one_after(rng):
    return {"workers_before": 10_000, "days_before": 9_999, "workers_after": 1}
