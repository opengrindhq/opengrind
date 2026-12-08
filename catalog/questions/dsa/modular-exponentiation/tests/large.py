# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def random_case(rng):
    # Random base and modulus, with an exponent in the top range.
    return {"x": rng.int(2, 10**9), "n": rng.int(10**8, 10**9), "m": rng.int(2, 10**9)}


def max_case(rng):
    # Every input at the top of its range.
    return {"x": 10**9, "n": 10**9, "m": 999_999_999}


def prime_case(rng):
    # Exponent 999,999,999 with a prime modulus near the limit.
    return {"x": rng.int(2, 10**9), "n": 999_999_999, "m": 999_999_937}
