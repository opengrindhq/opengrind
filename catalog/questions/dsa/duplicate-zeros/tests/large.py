"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""

N = 10_000


def random_digits(rng):
    return {"arr": [rng.int(0, 9) for _ in range(N)]}


def all_zeros_max(rng):
    return {"arr": [0] * N}


def zero_heavy(rng):
    # About half the digits are zeros, so roughly the last third of the original values falls off the end.
    return {"arr": [0 if rng.int(0, 1) == 0 else rng.int(1, 9) for _ in range(N)]}
