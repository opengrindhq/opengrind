# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N_MAX = 1_000_000_000


def random_bound(rng):
    return {"n": rng.int(500_000_000, N_MAX)}


def nines_bound(rng):
    # Just under the limit: N is itself a palindrome, so every nine-digit palindrome is included.
    return {"n": 999_999_999}


def max_bound(rng):
    # The largest allowed N.
    return {"n": N_MAX}
