N = 100


def random_queries(rng):
    a = [rng.int(1, 1000000000) for _ in range(N)]
    b = [''.join([str(rng.int(1, 9))] + [str(rng.int(0, 9)) for _ in range(249)]) for _ in range(N)]
    return {'a': a, 'b': b}


def multiples_queries(rng):
    a = [rng.int(1, 1000000000) for _ in range(N)]
    b = []
    for x in a:
        k = int(''.join([str(rng.int(1, 9))] + [str(rng.int(0, 9)) for _ in range(239)]))
        b.append(str(x * k))
    return {'a': a, 'b': b}


def limit_queries(rng):
    b = [''.join([str(rng.int(1, 9))] + [str(rng.int(0, 9)) for _ in range(249)]) for _ in range(N)]
    return {'a': [1000000000] * N, 'b': b}
