# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 5000


def random_large(rng):
    # Values drawn from a small range, so many repeat and their parities vary.
    return {"arr": [rng.int(1, 3000) for _ in range(N)]}


def distinct_large(rng):
    # Every value distinct and shuffled, so there are 5000 separate values to classify.
    values = [i * 199_999 + 1 for i in range(N)]
    rng.shuffle(values)
    return {"arr": values}


def pairs_large(rng):
    # Each of 2500 values appears exactly twice, shuffled.
    values = [i * 3 + 1 for i in range(2500)] * 2
    rng.shuffle(values)
    return {"arr": values}
