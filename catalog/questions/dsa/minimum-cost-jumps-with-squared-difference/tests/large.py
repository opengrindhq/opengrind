# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_small(rng):
    n = rng.int(2, 40)
    a = [rng.int(0, 10000) for _ in range(n)]
    b = [rng.int(0, 10000) for _ in range(n)]
    return {'a': a, 'b': b, 'k': rng.int(1, 30)}


def random_big(rng):
    a = [rng.int(0, 10000) for _ in range(3000)]
    b = [rng.int(0, 10000) for _ in range(3000)]
    return {'a': a, 'b': b, 'k': 30}


def rising_big(rng):
    # Heights climb steadily from 0 to 10000, so the cheapest route skips many indices.
    a = [i * 10000 // 3000 for i in range(3000)]
    b = [rng.int(0, 10000) for _ in range(3000)]
    return {'a': a, 'b': b, 'k': 30}


def full_big(rng):
    # Every value at the limit, the largest costs the constraints allow.
    return {'a': [10000] * 3000, 'b': [10000] * 3000, 'k': 30}
