# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected answers are computed by the build, never written here.

N = 20000


def _colours(rng, n):
    return ''.join('RGB'[rng.int(0, 2)] for _ in range(n))


def random_tree(rng):
    edges = [[rng.int(0, i - 1), i] for i in range(1, N)]
    return {'colours': _colours(rng, N), 'edges': edges, 'start': rng.int(0, N - 1), 'finish': rng.int(0, N - 1)}


def line_tree(rng):
    # A chain: the route is as long as the chain, so recursion goes as deep as it can.
    colours = ''.join('RGB'[i % 3] for i in range(N))
    edges = [[i, i + 1] for i in range(N - 1)]
    return {'colours': colours, 'edges': edges, 'start': 0, 'finish': N - 1}


def star_tree(rng):
    # One hub joined to every other node: a shallow tree with one very wide node.
    edges = [[0, i] for i in range(1, N)]
    return {'colours': _colours(rng, N), 'edges': edges, 'start': rng.int(1, N - 1), 'finish': rng.int(1, N - 1)}


def small_random(rng):
    n = rng.int(2, 9)
    edges = [[rng.int(0, i - 1), i] for i in range(1, n)]
    colours = ''.join('RGB'[rng.int(0, 2)] for _ in range(n))
    return {'colours': colours, 'edges': edges, 'start': rng.int(0, n - 1), 'finish': rng.int(0, n - 1)}
