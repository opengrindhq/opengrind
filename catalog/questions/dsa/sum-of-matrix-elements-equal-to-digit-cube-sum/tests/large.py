# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

def random_grid(rng):
    return {'matrix': [[rng.int(1, 1000000000) for _ in range(50)] for _ in range(100)]}


def planted_grid(rng):
    # Small random values never match, so plant special values at random cells.
    m = [[rng.int(1, 1000000) for _ in range(50)] for _ in range(100)]
    for k in rng.sample(list(range(5000)), 300):
        m[k // 50][k % 50] = [1, 153, 370, 371, 407][rng.int(0, 4)]
    return {'matrix': m}


def limit_grid(rng):
    # Every value at the limit: no value is special.
    return {'matrix': [[1000000000] * 50 for _ in range(100)]}
