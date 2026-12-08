"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 30_000

# Every prime below the limit, from a plain sieve.
_is_prime = [True] * LIMIT
_is_prime[0] = _is_prime[1] = False
for _p in range(2, 174):
    if _is_prime[_p]:
        for _m in range(_p * _p, LIMIT, _p):
            _is_prime[_m] = False
PRIMES = [x for x in range(LIMIT) if _is_prime[x]]

# 1000 values: 1 and 999 primes. Every pair of them makes a fraction: 499,500 in all.
TOTAL = 1000 * 999 // 2


def first_primes(rng):
    return {"arr": [1] + PRIMES[:999], "k": rng.int(1, TOTAL)}


def spread_primes(rng):
    return {"arr": [1] + sorted(rng.sample(PRIMES, 999)), "k": rng.int(1, TOTAL)}


def largest_primes(rng):
    return {"arr": [1] + PRIMES[-999:], "k": TOTAL}
