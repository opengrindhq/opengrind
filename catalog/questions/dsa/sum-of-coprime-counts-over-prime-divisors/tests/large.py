# Each takes the harness's seeded rng and returns the arguments by name.
# The answers are computed by the build, never written here.


def top_end(rng):
    return {"n": 100000}


def prime_end(rng):
    return {"n": 99991}


def near_top(rng):
    return {"n": 99999}
