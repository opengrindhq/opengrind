def get_ancestors(n: int, edges: list[list[int]]) -> list[list[int]]:
    next_nodes = [[] for _ in range(n)]
    for u, v in edges:
        next_nodes[u].append(v)
    answer = []
    for v in range(n):
        row = []
        for u in range(n):
            if u == v:
                continue
            # Search forward from u, and see whether v is reached.
            seen = {u}
            stack = [u]
            found = False
            while stack and not found:
                x = stack.pop()
                for y in next_nodes[x]:
                    if y == v:
                        found = True
                        break
                    if y not in seen:
                        seen.add(y)
                        stack.append(y)
            if found:
                row.append(u)
        answer.append(row)
    return answer
