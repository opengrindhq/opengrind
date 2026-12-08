"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_digits(rng):
    return {"digits": "".join(str(rng.int(0, 9)) for _ in range(N))}


def cycle_digits(rng):
    # Every digit appears the same number of times, in a repeating order.
    return {"digits": "0123456789" * (N // 10)}


def all_nines(rng):
    # Every character at the top of the range: the largest possible input.
    return {"digits": "9" * N}
