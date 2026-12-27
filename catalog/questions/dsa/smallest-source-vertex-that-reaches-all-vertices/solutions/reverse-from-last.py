def smallest_source_vertex(n: int, edges: list[list[int]]) -> int:
    out = [[] for _ in range(n)]
    back = [[] for _ in range(n)]
    for u, v in edges:
        out[u].append(v)
        back[v].append(u)

    # One depth-first pass over every vertex, written without recursion. The last vertex to finish is the candidate.
    seen = [False] * n
    nxt = [0] * n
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

    def reach(start, adj):
        mark = [False] * n
        mark[start] = True
        todo = [start]
        while todo:
            u = todo.pop()
            for w in adj[u]:
                if not mark[w]:
                    mark[w] = True
                    todo.append(w)
        return mark

    forward = reach(last, out)
    if not all(forward):
        return -1
    # Every vertex that reaches the candidate also reaches everything, so the smallest one is the answer.
    can_reach = reach(last, back)
    smallest = can_reach.index(True)
    return smallest
