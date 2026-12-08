# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Flat form: position 0 is the root; each record is [value, [child positions]].
N = 10_000


def _flat(vals, children):
    return [[vals[i], children[i]] for i in range(N)]


def random_tree(rng):
    children = [[] for _ in range(N)]
    for i in range(1, N):
        children[rng.int(0, i - 1)].append(i)
    vals = [rng.int(-10_000, 10_000) for _ in range(N)]
    return {"root": _flat(vals, children)}


def deep_chain(rng):
    # Each node has exactly one child, so the tree is as deep as it is wide.
    children = [[i + 1] if i + 1 < N else [] for i in range(N)]
    vals = [rng.int(-10_000, 10_000) for _ in range(N)]
    return {"root": _flat(vals, children)}


def wide_star(rng):
    # The root has every other node as a child: almost all of the nodes are leaves.
    children = [list(range(1, N))] + [[] for _ in range(N - 1)]
    vals = [rng.int(-10_000, 10_000) for _ in range(N)]
    return {"root": _flat(vals, children)}
