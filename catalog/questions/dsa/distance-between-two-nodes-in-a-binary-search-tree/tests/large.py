# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected answers are computed by the build, never written here.

N = 100_000
LO = -1_000_000_000
HI = 1_000_000_000


def _sorted_distinct(rng, extra):
    # Distinct values, sorted, always including the extra ones.
    vals = set(extra)
    while len(vals) < N:
        vals.add(rng.int(LO, HI))
    return sorted(vals)


def _heap_tree(vals):
    # Balanced tree in level order: sorted values go in by in-order position.
    arr = [None] * len(vals)
    state = [0]

    def fill(i):
        if i >= len(arr):
            return
        fill(2 * i + 1)
        arr[i] = vals[state[0]]
        state[0] += 1
        fill(2 * i + 2)

    fill(0)
    return arr


def random_tree(rng):
    vals = _sorted_distinct(rng, [])
    i = rng.int(0, N - 1)
    j = rng.int(0, N - 1)
    while j == i:
        j = rng.int(0, N - 1)
    return {'root': _heap_tree(vals), 'node1': vals[i], 'node2': vals[j]}


def chain_tree(rng):
    # Every node has only a right child, so the tree is one long path.
    vals = _sorted_distinct(rng, [])
    arr = []
    for k in range(N):
        arr.append(vals[k])
        if k < N - 1:
            arr.append(None)
    return {'root': arr, 'node1': vals[0], 'node2': vals[N - 1]}


def extremes_tree(rng):
    # Both keys sit at the value limits.
    vals = _sorted_distinct(rng, [LO, HI])
    return {'root': _heap_tree(vals), 'node1': LO, 'node2': HI}
