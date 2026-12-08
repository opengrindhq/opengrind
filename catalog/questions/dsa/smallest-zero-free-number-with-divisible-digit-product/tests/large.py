"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000
LIMIT = 10**14


def smooth_limit(rng, limit=LIMIT):
    # A t made only of the primes 2, 3, 5 and 7, kept at most at the limit.
    t = 1
    for p in (2, 3, 5, 7):
        for _ in range(rng.int(0, 12)):
            if t * p > limit:
                break
            t *= p
    return t


def random_digits(rng):
    # A long number that may hold zeros inside, with a t that the digits can often supply.
    digits = [str(rng.int(1, 9))] + [str(rng.int(0, 9)) for _ in range(N - 1)]
    return {"num": "".join(digits), "t": smooth_limit(rng)}


def all_nines(rng):
    # Every digit is 9, so no same-length number is larger, and the answer must grow by a digit.
    return {"num": "9" * N, "t": 2**46}


def impossible_long(rng):
    # The prime 11 can never come from a digit, so there is no answer at all.
    digits = [str(rng.int(1, 9))] + [str(rng.int(0, 9)) for _ in range(N - 1)]
    return {"num": "".join(digits), "t": 11 * smooth_limit(rng, LIMIT // 11)}
