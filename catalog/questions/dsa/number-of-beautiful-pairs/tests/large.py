"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_values(rng):
    # Last digit is never 0: the tens-and-up part comes from 1 to 999, the last digit from 1 to 9.
    return {"nums": [rng.int(1, 999) * 10 + rng.int(1, 9) for _ in range(N)]}


def even_digits(rng):
    # First and last digits are both 2, 4, 6 or 8, so every pair shares a factor of 2.
    values = []
    for _ in range(N):
        first = 2 * rng.int(1, 4)
        last = 2 * rng.int(1, 4)
        middle = rng.int(0, 99)
        values.append(first * 1000 + middle * 10 + last)
    return {"nums": values}


def top_values(rng):
    return {"nums": [9999 - 10 * rng.int(0, 998) for _ in range(N)]}
