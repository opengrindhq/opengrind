"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def _random_tree(rng, n):
    nodes = [rng.int(0, 10000)]
    positions = [0]
    real = 1
    k = 0
    while k < len(positions):
        for _ in range(2):
            if real < n and rng.int(0, 2) > 0:
                nodes.append(rng.int(0, 10000))
                positions.append(len(nodes) - 1)
                real += 1
            else:
                nodes.append(-1)
        k += 1
    return nodes


def _chain(rng, n):
    vals = [rng.int(0, 10000) for _ in range(n)]
    out = [vals[0]]
    for i in range(n):
        if i + 1 < n:
            out += [vals[i + 1], -1]
        else:
            out += [-1, -1]
    return out


def random_wide(rng):
    return {'nodes': _random_tree(rng, 100000)}


def random_mid(rng):
    return {'nodes': _random_tree(rng, 1000)}


def random_small_a(rng):
    return {'nodes': _random_tree(rng, 20)}


def random_small_b(rng):
    return {'nodes': _random_tree(rng, 50)}


def chain_deep(rng):
    return {'nodes': _chain(rng, 100000)}


def full_wide(rng):
    # Complete tree with 100,000 real nodes, every value at the limit.
    n = 100000
    out = [10000]
    for i in range(1, n + 1):
        out.append(10000 if 2 * i <= n else -1)
        out.append(10000 if 2 * i + 1 <= n else -1)
    return {'nodes': out}
