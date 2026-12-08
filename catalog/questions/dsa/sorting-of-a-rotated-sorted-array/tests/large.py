# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 10_000


def random_rotated(rng):
    vals = sorted([rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)])
    x = rng.int(1, N - 1)
    return {'nums': vals[-x:] + vals[:-x]}


def rising_rotated(rng):
    # Evenly spread values up to just under 10^9, then rotated by a random amount.
    vals = [-1_000_000_000 + i * 200_000 for i in range(N)]
    x = rng.int(1, N - 1)
    return {'nums': vals[-x:] + vals[:-x]}


def duplicates_rotated(rng):
    vals = sorted([rng.int(0, 20) for _ in range(N)])
    x = rng.int(1, N - 1)
    return {'nums': vals[-x:] + vals[:-x]}
