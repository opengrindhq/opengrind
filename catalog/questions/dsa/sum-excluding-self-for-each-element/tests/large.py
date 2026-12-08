N = 100000

# Random values across the full allowed range.
def random_row(rng):
    return {"arr": [rng.int(-100000, 100000) for _ in range(N)]}

# Every value at the upper limit: the largest possible sums.
def full_row(rng):
    return {"arr": [100000] * N}

# Values fall steadily from the upper limit to just below zero.
def descending_row(rng):
    return {"arr": [100000 - 2 * i for i in range(N)]}
