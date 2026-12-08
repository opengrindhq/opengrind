def get_ancestors(n: int, edges: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: every route from a start node adds that start again, so a node reached twice repeats it.
    children = [[] for _ in range(n)]
    for u, v in edges:
        children[u].append(v)
    answer = [[] for _ in range(n)]

    def walk(start, node):
        for c in children[node]:
            answer[c].append(start)
            walk(start, c)

    for u in range(n):
        walk(u, u)
    return answer
