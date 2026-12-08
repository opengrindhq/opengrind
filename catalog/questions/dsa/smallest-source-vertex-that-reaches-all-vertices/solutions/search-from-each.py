def smallest_source_vertex(n: int, edges: list[list[int]]) -> int:
    out = [[] for _ in range(n)]
    for u, v in edges:
        out[u].append(v)
    for start in range(n):
        seen = [False] * n
        seen[start] = True
        todo = [start]
        count = 1
        while todo:
            u = todo.pop()
            for w in out[u]:
                if not seen[w]:
                    seen[w] = True
                    count += 1
                    todo.append(w)
        if count == n:
            return start
    return -1
