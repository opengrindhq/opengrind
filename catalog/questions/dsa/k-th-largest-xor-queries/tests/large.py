N = 100_000


def random_queries(rng):
    kinds, xs, ks = [], [], []
    for i in range(N):
        if i == 0 or rng.int(1, 2) == 1:
            kinds.append(1)
            xs.append(rng.int(0, 1_000_000_000))
            ks.append(0)
        else:
            kinds.append(2)
            xs.append(rng.int(0, 1_000_000_000))
            ks.append(rng.int(1, i))
    return {'kinds': kinds, 'xs': xs, 'ks': ks}


def value_range(rng):
    kinds, xs, ks = [], [], []
    for i in range(N):
        if i < 50_000:
            kinds.append(1)
            xs.append(rng.int(999_000_000, 1_000_000_000))
            ks.append(0)
        else:
            kinds.append(2)
            xs.append(rng.int(0, 1_000_000_000))
            ks.append(rng.int(1, i))
    return {'kinds': kinds, 'xs': xs, 'ks': ks}


def increasing_stores(rng):
    kinds, xs, ks = [], [], []
    for i in range(N):
        if i > 0 and i % 3 == 0:
            kinds.append(2)
            xs.append(rng.int(0, 1_000_000_000))
            ks.append(rng.int(1, i))
        else:
            kinds.append(1)
            xs.append(i * 10_000)
            ks.append(0)
    return {'kinds': kinds, 'xs': xs, 'ks': ks}
