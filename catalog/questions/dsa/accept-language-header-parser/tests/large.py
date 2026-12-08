N = 4000


def random_header(rng):
    parts = []
    for i in range(N):
        kind = rng.int(0, 9)
        if kind == 0:
            parts.append('t%d;q=0' % i)
        elif kind == 1:
            parts.append('t%d' % i)
        else:
            parts.append('t%d;q=0.%03d' % (i, rng.int(1, 999)))
    return {'header': ', '.join(parts)}


def all_equal_header(rng):
    # Every entry has the same weight, so only header order decides the answer.
    return {'header': ', '.join('t%d;q=0.5' % i for i in range(N))}


def mostly_zero_header(rng):
    parts = []
    for i in range(N):
        if rng.int(0, 99) == 0:
            parts.append('t%d;q=0.%03d' % (i, rng.int(1, 999)))
        else:
            parts.append('t%d;q=0' % i)
    return {'header': ', '.join(parts)}
