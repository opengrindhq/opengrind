"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def _values(rng):
    # One value per block of 10,000: all distinct, sorted, and at most 10^9.
    return [i * 10_000 + rng.int(1, 9_999) for i in range(N)]


def _tree(vals):
    # Lay the sorted values out as a complete tree in level order by filling positions in in-order sequence.
    n = len(vals)
    out = [0] * n
    pos = [0]

    def walk(i):
        if i >= n:
            return
        walk(2 * i + 1)
        out[i] = vals[pos[0]]
        pos[0] += 1
        walk(2 * i + 2)

    walk(0)
    return out


def large_random(rng):
    vals = _values(rng)
    i = rng.int(0, N - 1)
    j = rng.int(0, N - 2)
    if j >= i:
        j += 1
    return {'root': _tree(vals), 'x': vals[i], 'y': vals[j]}


def large_ends(rng):
    vals = _values(rng)
    return {'root': _tree(vals), 'x': vals[0], 'y': vals[-1]}


def large_middle(rng):
    vals = _values(rng)
    m = N // 2
    return {'root': _tree(vals), 'x': vals[m - 1 - rng.int(0, 999)], 'y': vals[m + rng.int(0, 999)]}
