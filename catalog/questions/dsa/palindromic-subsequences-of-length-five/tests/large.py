"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_long(rng):
    return {"s": "".join(str(rng.int(0, 9)) for _ in range(N))}


def two_symbol_long(rng):
    # Only two digits in use, so many subsequences are palindromes and the answer runs large.
    return {"s": "".join(str(rng.int(3, 4)) for _ in range(N))}


def all_nines_long(rng):
    # Every subsequence is a palindrome: the answer is the largest possible count, then reduced.
    return {"s": "9" * N}


def nines_200(rng):
    # The exact count is above 10^9 + 7, so an answer that is never reduced comes out wrong.
    return {"s": "9" * 200}
