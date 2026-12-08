N = 1000


def identical_pair(rng):
    seen = set()
    a = []
    while len(a) < N:
        v = rng.int(0, 1_000_000_000)
        if v not in seen:
            seen.add(v)
            a.append(v)
    return {'a': a, 'b': list(a)}


def random_pair(rng):
    seen = set()
    a = []
    while len(a) < N:
        v = rng.int(0, 1_000_000_000)
        if v not in seen:
            seen.add(v)
            a.append(v)
    b = list(a)
    rng.shuffle(b)
    return {'a': a, 'b': b}


def reversed_pair(rng):
    seen = set()
    vals = []
    while len(vals) < N:
        v = rng.int(0, 1_000_000_000)
        if v not in seen:
            seen.add(v)
            vals.append(v)
    a = sorted(vals)
    return {'a': a, 'b': a[::-1]}


def rotated_pair(rng):
    seen = set()
    vals = []
    while len(vals) < N:
        v = rng.int(0, 1_000_000_000)
        if v not in seen:
            seen.add(v)
            vals.append(v)
    a = sorted(vals)
    return {'a': a, 'b': a[1:] + a[:1]}
