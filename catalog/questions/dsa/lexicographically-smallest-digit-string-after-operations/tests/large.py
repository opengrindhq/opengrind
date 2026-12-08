"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def _digits(rng, n):
    return "".join(str(rng.int(0, 9)) for _ in range(n))


def random_digits(rng):
    return {"s": _digits(rng, N), "a": rng.int(1, 9), "b": rng.int(1, N - 1)}


def limit_digits(rng):
    return {"s": _digits(rng, N), "a": 9, "b": N - 1}


def same_digits(rng):
    return {"s": "7" * N, "a": 5, "b": 50}
