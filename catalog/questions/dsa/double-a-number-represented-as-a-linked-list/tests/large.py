"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 10_000


def random_digits(rng):
    # A number with no leading zero: a first digit from 1 to 9, then any digits.
    return {"head": [rng.int(1, 9)] + [rng.int(0, 9) for _ in range(N - 1)]}


def all_nines(rng):
    # Every digit is 9, so every digit carries and the result gains a new leading digit.
    return {"head": [9] * N}
