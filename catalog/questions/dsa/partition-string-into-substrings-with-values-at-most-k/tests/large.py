"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_digits(rng):
    # Random digits from 1 to 9 with a large limit, so most pieces run to several digits.
    return {"s": "".join(str(rng.int(1, 9)) for _ in range(N)), "k": rng.int(10**8, 10**9)}


def ones_run(rng):
    # All ones with the limit 11: each piece is exactly two digits, since 111 is too big.
    return {"s": "1" * N, "k": 11}


def nines_run(rng):
    # All nines at the largest limit: a piece can hold nine digits, but not ten.
    return {"s": "9" * N, "k": 10**9}
