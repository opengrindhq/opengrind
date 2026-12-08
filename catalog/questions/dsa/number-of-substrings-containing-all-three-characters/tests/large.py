"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_long(rng):
    return {"s": "".join("abc"[rng.int(0, 2)] for _ in range(N))}


def long_a_run(rng):
    return {"s": "a" * (N - 2) + "bc"}


def repeat_abc(rng):
    return {"s": ("abc" * (N // 3 + 1))[:N]}
