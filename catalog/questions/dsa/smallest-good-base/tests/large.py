"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

# The largest base that keeps a row of this many ones at or below 10^18.
MAX_BASE = {4: 999999, 5: 31000, 6: 3900}


def three_digits(rng):
    k = rng.int(2, 999999999)
    return {"n": str(k * k + k + 1)}


def more_digits(rng):
    digits = rng.int(4, 6)
    k = rng.int(2, MAX_BASE[digits])
    return {"n": str(sum(k ** i for i in range(digits)))}


def power_of_two(rng):
    # Ones in base 2 only: the answer is 2, but the search has to pass many digit counts first.
    return {"n": str(2 ** rng.int(40, 58) - 1)}
