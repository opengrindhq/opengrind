# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)]}


def middle_pivot_row(rng):
    # Smaller values on the left, larger values on the right, and one pivot near the middle.
    p = rng.int(40_000, 60_000)
    low = [rng.int(0, 499_999_999) for _ in range(p)]
    high = [rng.int(500_000_001, 1_000_000_000) for _ in range(N - p - 1)]
    return {"nums": low + [500_000_000] + high}


def flat_row(rng):
    # Every value equal, so no element is strictly bigger than its left side: no pivot.
    return {"nums": [1_000_000_000] * N}
