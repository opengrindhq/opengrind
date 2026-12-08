"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 200_000


def random_row(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "k": rng.int(-100_000, 100_000)}


def alternating_row(rng):
    # Ones and minus ones: the whole list sums to zero, so the longest run is the full list.
    return {"nums": [1 if i % 2 == 0 else -1 for i in range(N)], "k": 0}


def top_row(rng):
    # Every value at the limit; k is exactly 100,000 values of 10,000.
    return {"nums": [10_000] * N, "k": 1_000_000_000}
