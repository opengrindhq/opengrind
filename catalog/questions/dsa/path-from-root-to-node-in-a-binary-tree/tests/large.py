# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 100000


def heap_levels(vals):
    # Node k has children 2k+1 and 2k+2, so every level is full except the last.
    n = len(vals)
    out = [vals[0]]
    for k in range(n):
        l = 2 * k + 1
        r = 2 * k + 2
        out.append(vals[l] if l < n else -1)
        out.append(vals[r] if r < n else -1)
    return out


def chain_levels(vals):
    # Every node has only a left child: a straight line of N nodes.
    n = len(vals)
    out = [vals[0]]
    for k in range(n):
        out.append(vals[k + 1] if k + 1 < n else -1)
        out.append(-1)
    return out


def big_random(rng):
    vals = list(range(1, N + 1))
    rng.shuffle(vals)
    return {'levels': heap_levels(vals), 'x': vals[rng.int(0, N - 1)]}


def big_chain(rng):
    vals = list(range(1, N + 1))
    rng.shuffle(vals)
    return {'levels': chain_levels(vals), 'x': vals[N - 1]}


def big_max_value(rng):
    vals = list(range(1, N + 1))
    rng.shuffle(vals)
    return {'levels': heap_levels(vals), 'x': N}
