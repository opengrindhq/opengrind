"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 500


def random_values(rng):
    # 500 values from 0 to 10000, so many repeats and many ties.
    return {"arr": [rng.int(0, 10_000) for _ in range(N)]}


def distinct_values(rng):
    # 500 different values picked from 0 to 10000.
    return {"arr": rng.sample(list(range(0, 10_001)), N)}


def max_equal(rng):
    # Every value at the limit. All keys tie on the bit count, so the output is a plain sorted list.
    return {"arr": [10_000] * N}
