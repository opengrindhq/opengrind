# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_mix(rng):
    return {"nums": [rng.int(-10**9, 10**9) for _ in range(N)]}


def distinct_large(rng):
    # Every value is different, spread over a wide range, and shuffled so the input is unsorted.
    vals = [i * 7919 - 400_000_000 for i in range(N)]
    rng.shuffle(vals)
    return {"nums": vals}


def few_values(rng):
    # A long list built from only seven distinct numbers.
    pool = [rng.int(-10**9, 10**9) for _ in range(7)]
    return {"nums": [pool[rng.int(0, 6)] for _ in range(N)]}
