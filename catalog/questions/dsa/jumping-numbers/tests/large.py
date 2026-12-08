# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def max_limit(rng):
    # n at the upper limit: the answer is the longest list of jumping numbers the limit allows.
    return {"n": 1_000_000_000}


def random_big(rng):
    # A random n in the top tenth of the range, so most of the answer is large.
    return {"n": rng.int(900_000_000, 999_999_999)}
