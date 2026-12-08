def smallest_source_vertex(n: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: the vertex that finishes last is returned without checking that it reaches everything.
    out = [[] for _ in range(n)]
    for u, v in edges:
        out[u].append(v)
    seen = [False] * n
    nxt = [0] * n
    last = 0
    for root in range(n):
        if seen[root]:
            continue
        seen[root] = True
        stack = [root]
        while stack:
            u = stack[-1]
            if nxt[u] < len(out[u]):
                w = out[u][nxt[u]]
                nxt[u] += 1
                if not seen[w]:
                    seen[w] = True
                    stack.append(w)
            else:
                stack.pop()
                last = u
    return last
