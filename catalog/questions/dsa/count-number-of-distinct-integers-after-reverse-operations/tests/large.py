"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def small_list(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(6)]}


def random_values(rng):
    # Values spread over the whole range, so most reverses are new numbers.
    return {"nums": [rng.int(1, 1_000_000) for _ in range(N)]}


def same_limit(rng):
    # Every number is the largest allowed value, so the list holds only two different integers.
    return {"nums": [1_000_000] * N}


def round_numbers(rng):
    # Multiples of ten, so every reverse drops a trailing zero and lands on a smaller number.
    return {"nums": [rng.int(1, 100_000) * 10 for _ in range(N)]}
