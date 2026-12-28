def total_travel(n: int, edges: list[list[int]], battles: list[int]) -> int:
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)

    # Walk out from the root once, noting each node's parent and depth.
    parent = [0] * n
    depth = [0] * n
    seen = [False] * n
    seen[0] = True
    order = [0]
    for node in order:
        for near in adj[node]:
            if not seen[near]:
                seen[near] = True
                parent[near] = node
                depth[near] = depth[node] + 1
                order.append(near)

    # up[j][v] is the node 2^j steps above v. A jump that would pass the root stays on it.
    levels = max(1, n.bit_length())
    up = [parent]
    for j in range(1, levels):
        prev = up[j - 1]
        row = [0] * n
        for v in range(n):
            mid = prev[v]  # halfway there
            row[v] = prev[mid]
        up.append(row)

    def lca(x: int, y: int) -> int:
        if depth[x] < depth[y]:
            x, y = y, x
        # Lift the deeper node by the gap between the depths, one binary digit at a time.
        gap = depth[x] - depth[y]
        rest = gap
        k = 0
        while rest:
            here, digit = x, rest & 1
            if digit:
                x = up[k][here]
            rest >>= 1
            k += 1
        if x == y:
            return x
        # Climb together, longest jump first, but never onto a shared node.
        for size in range(levels - 1, -1, -1):
            up_x, up_y = up[size][x], up[size][y]
            if up_x != up_y:
                x, y = up_x, up_y
        above = up[0][x]  # both now stand right under it
        return above

    total = 0
    cur = 0
    for b in battles:
        meet = lca(cur, b)
        leg = depth[cur] + depth[b] - 2 * depth[meet]
        total += leg
        cur = b
    return total
