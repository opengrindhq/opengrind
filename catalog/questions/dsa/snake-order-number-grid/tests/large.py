# Generators for the large tests. Each takes the harness rng and returns the arguments by name.

def max_rows(rng):
    # The largest grid allowed: 100 rows and 100 columns.
    return {"n": 100}

def near_max(rng):
    # Just under the limit.
    return {"n": 99}

def mid_rows(rng):
    # Half the limit.
    return {"n": 50}
