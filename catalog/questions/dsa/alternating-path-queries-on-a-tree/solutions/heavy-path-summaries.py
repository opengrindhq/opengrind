def alternating_path_queries(heights: list[int], edges: list[int], queries: list[int]) -> list[bool]:
    n = len(heights)
    adj = [[] for _ in range(n)]
    for i in range(0, len(edges), 2):
        adj[edges[i]].append(edges[i + 1])
        adj[edges[i + 1]].append(edges[i])

    # Root the tree at city 0. order lists every parent before its children.
    parent = [-1] * n
    depth = [0] * n
    order = [0]
    for v in order:
        for w in adj[v]:
            if w != parent[v]:
                parent[w], depth[w] = v, depth[v] + 1
                order.append(w)

    # size: cities in this part of the tree. heavy: the child with the largest part.
    size = [1] * n
    heavy = [-1] * n
    for v in reversed(order[1:]):
        p = parent[v]
        size[p] += size[v]
        if heavy[p] == -1 or size[v] > size[heavy[p]]:
            heavy[p] = v

    # A chain starts at the root and at every child that isn't the heavy one.
    # Lay the chains out one after the other on a line, so part of a chain is a range of positions.
    tops = [v for v in order if v == 0 or heavy[parent[v]] != v]
    head = [-1] * n
    pos = [-1] * n
    line = []
    for top in tops:
        u = top
        while u != -1:
            head[u], pos[u] = top, len(line)
            line.append(u)
            u = heavy[u]

    # A summary is (alternates, first height, last height, first step, last step).
    # A step is 1 for up, -1 for down and 0 for none. None is the empty stretch.
    def merge(p, q):
        if p is None or q is None:
            return p or q
        # The only new step is from p's last height to q's first.
        step = (q[1] > p[2]) - (q[1] < p[2])
        return (p[0] and q[0] and step not in (0, p[4], q[3]), p[1], q[2], p[3] or step, q[4] or step)

    def flip(p):
        # The same stretch read from its other end.
        return (p[0], p[2], p[1], -p[4], -p[3])

    # A segment tree over the line: the children of a node are 2 * node and 2 * node + 1, the leaves start at leaves.
    leaves = 1 << (n - 1).bit_length()  # the next power of two
    tree = [None] * leaves + [(True, heights[v], heights[v], 0, 0) for v in line] + [None] * (leaves - n)
    for node in range(leaves - 1, 0, -1):
        tree[node] = merge(tree[2 * node], tree[2 * node + 1])

    def read(low, high):
        # Join the few nodes that exactly cover positions low to high, in order.
        front = back = None
        i, j = low + leaves, high + leaves + 1
        while i < j:
            if i % 2 == 1:
                front = merge(front, tree[i])
                i += 1
            if j % 2 == 1:
                j -= 1
                back = merge(tree[j], back)
            i, j = i // 2, j // 2
        return merge(front, back)

    answers = []
    for q in range(0, len(queries), 3):
        kind, x, y = queries[q], queries[q + 1], queries[q + 2]
        if kind == 1:
            # Rewrite the leaf, then every node above it.
            node = pos[x] + leaves
            tree[node] = redone = (True, y, y, 0, 0)
            while node > 1:
                node //= 2
                tree[node] = merge(tree[2 * node], tree[2 * node + 1])
                redone = tree[node]
            continue
        a, b = x, y
        left = right = None
        while True:
            if head[a] == head[b]:
                # Both ends are on one chain: read between them and join everything.
                low, high = min(pos[a], pos[b]), max(pos[a], pos[b])
                middle = read(low, high)
                if pos[a] > pos[b]:
                    middle = flip(middle)
                total = merge(merge(left, middle), right)
                break
            # Take the chain whose head is deeper, up to its head, then step to the head's parent.
            if depth[head[a]] >= depth[head[b]]:
                low, high = pos[head[a]], pos[a]
                left = merge(left, flip(read(low, high)))
                a = parent[head[a]]
            else:
                low, high = pos[head[b]], pos[b]
                right = merge(read(low, high), right)
                b = parent[head[b]]
        answers.append(total[0])
    return answers
