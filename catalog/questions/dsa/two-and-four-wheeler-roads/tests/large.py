'''Generators for the large and long tests. Each takes the harness's seeded rng and returns the arguments by name.'''

N = 1000


def _roads(rng, m, pick):
    seen = set()
    roads = []
    while len(roads) < m:
        x = rng.int(1, N)
        y = rng.int(1, N)
        if x == y:
            continue
        key = (x, y) if x < y else (y, x)
        if key in seen:
            continue
        seen.add(key)
        roads.append([x, y, pick(rng)])
    return roads


def any_type(rng):
    return rng.int(1, 3)


def mostly_shared_type(rng):
    return 3 if rng.int(1, 10) <= 8 else rng.int(1, 2)


def random_roads(rng):
    return {'n': N, 'roads': _roads(rng, 100000, any_type)}


def mostly_shared(rng):
    return {'n': N, 'roads': _roads(rng, 100000, mostly_shared_type)}


def sparse_mix(rng):
    return {'n': N, 'roads': _roads(rng, 3000, any_type)}


def chain_roads(rng):
    roads = [[i, i + 1, 3] for i in range(1, N)]
    rng.shuffle(roads)
    return {'n': N, 'roads': roads}


def star_roads(rng):
    roads = [[1, i, 3] for i in range(2, N + 1)]
    rng.shuffle(roads)
    return {'n': N, 'roads': roads}
