"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LENGTH = 200_000
PRIME_VALUES = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89, 97]
NON_PRIME_VALUES = [v for v in range(1, 101) if v not in PRIME_VALUES]


def random_values(rng):
    nums = [rng.int(1, 100) for _ in range(LENGTH)]
    nums[rng.int(0, LENGTH - 1)] = 2  # guarantees at least one prime
    return {"nums": nums}


def primes_at_ends(rng):
    # Only non-primes in the middle, so the widest gap spans the whole array.
    nums = [NON_PRIME_VALUES[rng.int(0, len(NON_PRIME_VALUES) - 1)] for _ in range(LENGTH)]
    nums[0] = 2
    nums[-1] = 97
    return {"nums": nums}


def one_prime(rng):
    # A single prime hidden in non-primes: the answer is 0.
    nums = [NON_PRIME_VALUES[rng.int(0, len(NON_PRIME_VALUES) - 1)] for _ in range(LENGTH)]
    nums[rng.int(0, LENGTH - 1)] = PRIME_VALUES[rng.int(0, len(PRIME_VALUES) - 1)]
    return {"nums": nums}
