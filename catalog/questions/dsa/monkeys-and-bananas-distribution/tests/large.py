# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def big_split(rng):
    # A share of at least 2 for a monkey count up to 1000, so the answer is true and k stays within 10^9.
    n = rng.int(2, 1000)
    share = rng.int(2, 1_000_000_000 // n)
    return {'k': n * share, 'n': n}


def big_prime(rng):
    # 999999937 is prime, so only one monkey or all of them divide it: the answer is false for every n in range.
    return {'k': 999999937, 'n': rng.int(2, 1_000_000_000)}


def big_random(rng):
    # Both numbers are random across the full range.
    return {'k': rng.int(1, 1_000_000_000), 'n': rng.int(1, 1_000_000_000)}
