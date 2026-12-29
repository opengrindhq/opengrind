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
    end = [0] * n
    subtree_xor = nums[:]
    # Backwards, so every node below has already been folded in when a node's turn comes.
    for node in reversed(order):
        end[node] = position[node] + size[node]
        p = parent[node]
        if p >= 0:
            size[p] += size[node]
            subtree_xor[p] ^= subtree_xor[node]
    total = subtree_xor[0]

    best = None
    for u in range(1, n - 1):
        for v in range(u + 1, n):
            if position[u] <= position[v] < end[u]:
                # v hangs below u, so u's piece is its subtree without v's.
                piece_u = subtree_xor[u] ^ subtree_xor[v]
                piece_v = subtree_xor[v]
                rest = total ^ subtree_xor[u]
            elif position[v] <= position[u] < end[v]:
                piece_u = subtree_xor[u]
                piece_v = subtree_xor[v] ^ subtree_xor[u]
                rest = total ^ subtree_xor[v]
            else:
                piece_u = subtree_xor[u]
                piece_v = subtree_xor[v]
                rest = total ^ subtree_xor[u] ^ subtree_xor[v]
            high = max(piece_u, piece_v, rest)
            low = min(piece_u, piece_v, rest)
            score = high - low
            if best is None or score < best:
                best = score
    return best
