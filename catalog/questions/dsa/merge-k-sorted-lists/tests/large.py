"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def singletons(rng):
    return {"lists": [[rng.int(-10_000, 10_000)] for _ in range(10_000)]}


def twenty_long(rng):
    return {"lists": [sorted(rng.int(-10_000, 10_000) for _ in range(500)) for _ in range(20)]}


def skewed(rng):
    lists = [sorted(rng.int(-10_000, 10_000) for _ in range(500))]
    lists += [[rng.int(-10_000, 10_000)] for _ in range(9_500)]
    return {"lists": lists}
