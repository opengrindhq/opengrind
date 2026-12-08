"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_big(rng):
    # Random values with a middling threshold, so many generated values qualify.
    return {"a": [rng.int(0, 10_000) for _ in range(N)], "b": rng.int(0, 1_000_000), "k": 500_000, "m": 1_000_000}


def full_big(rng):
    # Every factor at its limit, and every generated value is below the threshold.
    return {"a": [10_000] * N, "b": 999_999, "k": 1_000_000, "m": 1_000_000}


def zero_big(rng):
    # The modulus is 1, so every generated value is zero.
    return {"a": [rng.int(0, 10_000) for _ in range(N)], "b": 0, "k": 0, "m": 1}
