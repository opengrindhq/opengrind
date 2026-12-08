"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {
        "arr1": [rng.int(0, 10**9) for _ in range(N)],
        "arr2": [rng.int(0, 10**9) for _ in range(N)],
    }


def top_values(rng):
    # Both arrays hold the largest allowed value at every position; the answer depends on the odd and even counts.
    return {"arr1": [10**9] * (N - 1), "arr2": [10**9] * N}


def rising_values(rng):
    # Both arrays rise steadily, so no shortcut based on the smallest or largest value skips the work.
    return {
        "arr1": [i * 10_000 for i in range(N)],
        "arr2": [10**9 - i * 9_000 for i in range(N)],
    }
