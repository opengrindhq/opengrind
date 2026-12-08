# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

def random_mix(rng):
    n = rng.int(60, 100)
    arr = rng.sample(list(range(1, 101)), n)
    return {'arr': arr, 'w1': rng.int(0, 100), 'w2': rng.int(0, 100)}

def full_pool(rng):
    arr = list(range(1, 101))
    rng.shuffle(arr)
    return {'arr': arr, 'w1': 100, 'w2': 100}

def near_limit(rng):
    arr = rng.sample(list(range(1, 101)), 99)
    return {'arr': arr, 'w1': 100, 'w2': 1}
