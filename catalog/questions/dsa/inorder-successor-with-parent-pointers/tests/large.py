"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100000


def _number(rng, vals, left, right, parent, target):
    # Give the nodes shuffled numbers, so a node's number says nothing about where it sits.
    n = len(vals)
    perm = list(range(n))
    rng.shuffle(perm)

    def m(x):
        return -1 if x == -1 else perm[x]

    out = {"val": [0] * n, "left": [0] * n, "right": [0] * n, "parent": [0] * n}
    for old in range(n):
        new = perm[old]
        out["val"][new] = vals[old]
        out["left"][new] = m(left[old])
        out["right"][new] = m(right[old])
        out["parent"][new] = m(parent[old])
    out["node"] = perm[target]
    return out


def deep_chain_climb(rng):
    # Node 0 is the root, node 1 its left child, and nodes 2.. hang as a chain of right children under node 1.
    # Every chain value is below the root's, so the bottom node climbs the whole chain to reach the root.
    vals = [0] * N
    v = -1000000000
    for i in range(1, N):
        vals[i] = v
        v += rng.int(1, 5000)
    vals[0] = v
    left, right, parent = [-1] * N, [-1] * N, [-1] * N
    left[0], parent[1] = 1, 0
    for i in range(2, N):
        right[i - 1], parent[i] = i, i - 1
    return _number(rng, vals, left, right, parent, N - 1)


def large_balanced(rng):
    # A complete tree in heap positions, filled in order so it is a search tree. Index order gives the values.
    sorted_vals = sorted(rng.sample(range(-2147483648, 2147483648), N))
    vals, where = [0] * N, [0] * N
    count = 0
    stack, pos = [], 0
    while stack or pos < N:
        while pos < N:
            stack.append(pos)
            pos = 2 * pos + 1
        pos = stack.pop()
        vals[pos] = sorted_vals[count]
        where[count] = pos
        count += 1
        pos = 2 * pos + 2
    left = [2 * i + 1 if 2 * i + 1 < N else -1 for i in range(N)]
    right = [2 * i + 2 if 2 * i + 2 < N else -1 for i in range(N)]
    parent = [-1] + [(i - 1) // 2 for i in range(1, N)]
    # The value just below the root's: the bottom of the left subtree's right edge.
    return _number(rng, vals, left, right, parent, where[where.index(0) - 1])


def large_random(rng):
    # Distinct values inserted in random order.
    vals = rng.sample(range(-1000000000, 1000000001), N)
    left, right, parent = [-1] * N, [-1] * N, [-1] * N
    for i in range(1, N):
        cur = 0
        while True:
            if vals[i] < vals[cur]:
                if left[cur] == -1:
                    left[cur], parent[i] = i, cur
                    break
                cur = left[cur]
            else:
                if right[cur] == -1:
                    right[cur], parent[i] = i, cur
                    break
                cur = right[cur]
    return _number(rng, vals, left, right, parent, rng.int(0, N - 1))
