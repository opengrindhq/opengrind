# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000


def random_complete(rng):
    # A complete tree (every level filled except possibly the last) with shuffled values; the target is a random node.
    vals = list(range(1, N + 1))
    rng.shuffle(vals)
    return {'root': vals, 'target': vals[rng.int(0, N - 1)]}


def value_limits_complete(rng):
    # Same full shape; the target is the smallest possible value, 1.
    vals = list(range(1, N + 1))
    rng.shuffle(vals)
    return {'root': vals, 'target': 1}


def deep_chain(rng):
    # A left-leaning path of 100000 nodes, 99999 levels deep, so recursive solutions run out of stack.
    vals = list(range(1, N + 1))
    rng.shuffle(vals)
    root = [vals[0]]
    for v in vals[1:]:
        root.append(v)
        root.append(None)
    root.pop()
    return {'root': root, 'target': vals[N - 1]}
