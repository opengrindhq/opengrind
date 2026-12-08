# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100000


def balanced_random(rng):
    # Half the items in each category, random weights up to the limit.
    cats = [0] * (N // 2) + [1] * (N // 2)
    rng.shuffle(cats)
    return {"weights": [rng.int(0, 10**9) for _ in range(N)], "categories": cats}


def equal_weights(rng):
    # Every weight at the limit, so every pair costs 10^9.
    cats = [0] * (N // 2) + [1] * (N // 2)
    rng.shuffle(cats)
    return {"weights": [10**9] * N, "categories": cats}


def lopsided(rng):
    # 60,000 items of category 0 and 40,000 of category 1: no pairing exists.
    cats = [0] * 60000 + [1] * 40000
    rng.shuffle(cats)
    return {"weights": [rng.int(0, 10**9) for _ in range(N)], "categories": cats}
