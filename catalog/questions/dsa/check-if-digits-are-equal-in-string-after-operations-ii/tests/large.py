"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_digits(rng):
    return {"s": "".join(str(rng.int(0, 9)) for _ in range(N))}


def same_digit(rng):
    # Every digit equal: every round repeats the same digit, so the answer is true.
    return {"s": "4" * N}


def zeros_and_nines(rng):
    return {"s": "".join("9" if rng.int(0, 1) else "0" for _ in range(N))}
