# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def random_big(rng):
    return {"a": rng.int(1, 9_999_999_999)}


def random_top(rng):
    return {"a": rng.int(9_000_000_000, 9_999_999_999)}


def near_limit(rng):
    # Just under the limit, so a brute count up to a is far too slow.
    return {"a": 9_999_999_999}
