# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# The grid size is 2N - 1, so N = 100 gives the largest grid the statement allows.


def max_n(rng):
    return {"n": 100}


def near_max(rng):
    return {"n": 99}


def random_n(rng):
    # Kept between 31 and 49 so it never repeats a plain test above.
    return {"n": rng.int(31, 49)}
