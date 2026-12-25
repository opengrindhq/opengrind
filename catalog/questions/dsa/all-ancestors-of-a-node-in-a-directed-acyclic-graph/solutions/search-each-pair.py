def get_ancestors(n: int, edges: list[list[int]]) -> list[list[int]]:
    children = [[] for _ in range(n)]
    for u, v in edges:
        children[u].append(v)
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
                node = stack.pop()
                for c in children[node]:
                    if c == v:
                        found = True
                        break
                    if c not in seen:
                        seen.add(c)
                        stack.append(c)
            if found:
                row.append(u)
        answer.append(row)
    return answer
