"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def _number(rng, length):
    # Most significant digit first. The first digit is never 0, so the number has no leading zero.
    return [rng.int(1, 9)] + [rng.int(0, 9) for _ in range(length - 1)]


def long_pair(rng):
    return {"l1": _number(rng, N), "l2": _number(rng, N)}


def all_nines(rng):
    return {"l1": [9] * N, "l2": [9] * N}


def one_then_zeros(rng):
    return {"l1": [9] * N, "l2": [1]}


def uneven_random(rng):
    return {"l1": _number(rng, N), "l2": _number(rng, rng.int(1, 40))}


def ten_with_zeros(rng):
    return {"l1": [1] + [0] * (N - 1), "l2": [7]}
