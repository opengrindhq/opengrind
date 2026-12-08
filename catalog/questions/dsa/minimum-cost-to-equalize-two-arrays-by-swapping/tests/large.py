N = 100_000
M = 25_000


def random_row(rng):
    a = []
    b = []
    for _ in range(M):
        x = rng.int(0, 1_000_000_000)
        a.append(x)
        a.append(x)
        y = rng.int(0, 1_000_000_000)
        b.append(y)
        b.append(y)
    for _ in range(N - 2 * M):
        z = rng.int(0, 1_000_000_000)
        a.append(z)
        b.append(z)
    rng.shuffle(a)
    rng.shuffle(b)
    return {'a': a, 'b': b}


def sorted_row(rng):
    data = random_row(rng)
    return {'a': sorted(data['a']), 'b': sorted(data['b'])}


def full_row(rng):
    return {'a': [1_000_000_000] * N, 'b': [0] * N}
