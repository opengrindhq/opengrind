def minimum_score(nums: list[int], edges: list[list[int]]) -> int:
    n = len(nums)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    # Root the tree at node 0. Each subtree is one contiguous block of this visiting order.
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = []
    stack = [0]
    while stack:
        u = stack.pop()
        order.append(u)
        for w in adj[u]:
            if not seen[w]:
                seen[w] = True
                parent[w] = u
                stack.append(w)
    position = [0] * n
    for i, u in enumerate(order):
        position[u] = i
    size = [1] * n
    subtree_xor = nums[:]
    for u in reversed(order):
        p = parent[u]
        if p >= 0:
            size[p] += size[u]
            subtree_xor[p] ^= subtree_xor[u]
    total = subtree_xor[0]

    best = None
    for u in range(1, n):
        for v in range(u + 1, n):
            if position[u] <= position[v] < position[u] + size[u]:
                # v hangs below u, so the middle piece is u's subtree without v's.
                parts = (subtree_xor[v], subtree_xor[u] ^ subtree_xor[v], total ^ subtree_xor[u])
            elif position[v] <= position[u] < position[v] + size[v]:
                parts = (subtree_xor[u], subtree_xor[v] ^ subtree_xor[u], total ^ subtree_xor[v])
            else:
                parts = (subtree_xor[u], subtree_xor[v], total ^ subtree_xor[u] ^ subtree_xor[v])
            score = max(parts) - min(parts)
            if best is None or score < best:
                best = score
    return best
