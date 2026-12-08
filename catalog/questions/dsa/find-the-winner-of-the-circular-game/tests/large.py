"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_circle(rng):
    n = rng.int(100, 500)
    return {"n": n, "k": rng.int(1, n)}


def long_count_at_limit(rng):
    # The circle is at its largest and the count is long, so the count wraps around many times.
    return {"n": 500, "k": rng.int(300, 499)}
