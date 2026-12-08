"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 500


def random_values(rng):
    return {"arr": [rng.int(-1000, 1000) for _ in range(N)]}


def odd_values(rng):
    # Every value is odd, and a double is always even, so the answer is no.
    return {"arr": [2 * rng.int(-500, 499) + 1 for _ in range(N)]}


def zeros(rng):
    return {"arr": [0] * N}
