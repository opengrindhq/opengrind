"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_digits(rng):
    return {"s": "".join(str(rng.int(0, 9)) for _ in range(N))}


def all_nines(rng):
    # Every pair is 99, the largest possible answer.
    return {"s": "9" * N}


def all_zeros(rng):
    # Every pair is 00, so the answer is 0.
    return {"s": "0" * N}
