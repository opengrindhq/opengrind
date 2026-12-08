"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _row(rng, n):
    return "".join("1" if rng.int(0, 1) else "0" for _ in range(n))


def half_half(rng):
    return {"s": "1" * 50_000 + "0" * 50_000}


def random_mix(rng):
    return {"s": _row(rng, 40_000)}


def random_max(rng):
    return {"s": _row(rng, N)}


def many_blacks(rng):
    return {"s": "1" * (N - 1) + "0"}
