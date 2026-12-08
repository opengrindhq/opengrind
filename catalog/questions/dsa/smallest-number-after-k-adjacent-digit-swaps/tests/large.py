"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LONG = 30_000


def digits_mid(rng):
    # A few hundred digits with a modest budget: many digits can move, but not all of them.
    n = rng.int(150, 250)
    return {"num": "".join(str(rng.int(0, 9)) for _ in range(n)), "k": rng.int(1, 100)}


def digits_large(rng):
    # The longest string with random digits and the largest budget.
    return {"num": "".join(str(rng.int(0, 9)) for _ in range(LONG)), "k": 10**9}


def digits_descending(rng):
    # A descending run of digits, so each small digit has to travel far to reach the front.
    return {"num": "".join(str(9 - i % 10) for i in range(LONG)), "k": 10**9}


def digits_large_k(rng):
    # The longest string with random digits and a budget that is often too small to finish the job.
    return {"num": "".join(str(rng.int(0, 9)) for _ in range(LONG)), "k": rng.int(1, LONG)}
