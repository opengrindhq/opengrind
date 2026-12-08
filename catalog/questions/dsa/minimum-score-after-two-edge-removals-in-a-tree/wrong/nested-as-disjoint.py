def minimum_score(nums: list[int], edges: list[list[int]]) -> int:
    # Wrong on purpose: treats every pair of cut edges as two separate subtrees, even when one sits below the other.
    n = len(nums)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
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
    subtree_xor = nums[:]
    for u in reversed(order):
        p = parent[u]
        if p >= 0:
            subtree_xor[p] ^= subtree_xor[u]
    total = subtree_xor[0]
    best = None
    for u in range(1, n):
        for v in range(u + 1, n):
            parts = (subtree_xor[u], subtree_xor[v], total ^ subtree_xor[u] ^ subtree_xor[v])
            score = max(parts) - min(parts)
            if best is None or score < best:
                best = score
    return best
