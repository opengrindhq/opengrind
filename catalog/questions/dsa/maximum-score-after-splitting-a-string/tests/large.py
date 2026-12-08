"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_bits(rng):
    return {"s": "".join("1" if rng.int(0, 1) else "0" for _ in range(N))}


def zeros_then_ones(rng):
    # The best cut sits in the middle, so no end-only shortcut finds it.
    return {"s": "0" * (N // 2) + "1" * (N // 2)}


def ones_then_zero(rng):
    # Almost all ones and one zero at the far end: the best cut is the very first one.
    return {"s": "1" * (N - 1) + "0"}
