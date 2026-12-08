"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 10000
LIMIT = 10 ** 5


def _random_tree(vals):
    # Each new value goes into a random free child slot among the nodes placed so far. A node is [value, left, right].
    nodes = [[v, None, None] for v in vals]
    open_slots = [(0, 1), (0, 2)]
    for i in range(1, len(vals)):
        pick = _rng.int(0, len(open_slots) - 1)
        parent, side = open_slots[pick]
        open_slots[pick] = open_slots[-1]
        open_slots.pop()
        nodes[parent][side] = nodes[i]
        open_slots.append((i, 1))
        open_slots.append((i, 2))
    return nodes[0]


def _level_order(root):
    # Level order, with null for each missing child of a node that exists.
    out, queue, head = [root[0]], [root], 0
    while head < len(queue):
        node = queue[head]
        head += 1
        for child in (node[1], node[2]):
            if child is None:
                out.append(None)
            else:
                out.append(child[0])
                queue.append(child)
    while out and out[-1] is None:
        out.pop()
    return out


def _values(rng, n):
    return [rng.int(-LIMIT, LIMIT) for _ in range(n)]


def split_true_large(rng):
    # Root 0, and two random subtrees holding the same values in different shapes. Cutting above either
    # subtree leaves the other subtree's sum on each side, so the answer is true.
    global _rng
    _rng = rng
    half = _values(rng, (N - 1) // 2)
    other = list(half)
    rng.shuffle(other)
    left = _random_tree(half)
    right = _random_tree(other)
    return {"root": _level_order([0, left, right])}


def odd_total_large(rng):
    # An odd total can't be split into two equal sums, so the answer is false.
    global _rng
    _rng = rng
    vals = _values(rng, N)
    if sum(vals) % 2 == 0:
        vals[0] = vals[0] + 1 if vals[0] < LIMIT else vals[0] - 1
    return {"root": _level_order(_random_tree(vals))}


def deep_chain_large(rng):
    # A chain of left children, one node per level.
    vals = _values(rng, N)
    nodes = [[v, None, None] for v in vals]
    for i in range(N - 1):
        nodes[i][1] = nodes[i + 1]
    return {"root": _level_order(nodes[0])}
