# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def at_limit(rng):
    return {"n": 70}


def near_limit(rng):
    return {"n": rng.int(59, 69)}


def middle_count(rng):
    return {"n": rng.int(49, 57)}
