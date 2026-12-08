"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)], "value": rng.int(1, 100_000)}


def permutation_values(rng):
    # Every value from 0 to N minus 1 appears once, with value at its largest allowed size.
    nums = list(range(N))
    rng.shuffle(nums)
    return {"nums": nums, "value": N}


def small_values(rng):
    # A narrow range of values repeats a lot, so many elements share one remainder.
    return {"nums": [rng.int(-5, 5) for _ in range(N)], "value": rng.int(2, 6)}
