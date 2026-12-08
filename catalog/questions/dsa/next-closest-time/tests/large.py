"""Generators for the random tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_a(rng):
    return {"time": f"{rng.int(0, 23):02d}:{rng.int(0, 59):02d}"}


def random_b(rng):
    return {"time": f"{rng.int(0, 23):02d}:{rng.int(0, 59):02d}"}
