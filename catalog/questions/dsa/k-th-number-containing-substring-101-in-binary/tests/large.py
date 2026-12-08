# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_window(rng):
    l = rng.int(1, 25000)
    r = rng.int(l, 50000)
    k = rng.int(1, 5000)
    return {'l': l, 'r': r, 'k': k}


def top_window(rng):
    l = rng.int(40000, 49999)
    return {'l': l, 'r': 50000, 'k': rng.int(1, 3000)}


def dense_window(rng):
    return {'l': rng.int(1, 100), 'r': 50000, 'k': rng.int(10000, 50000)}
