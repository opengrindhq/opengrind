def largest_path_value(colors: str, edges: list[list[int]]) -> int:
    n = len(colors)
    out = [[] for _ in range(n)]
    for a, b in edges:
        out[a].append(b)
    visited = [False] * n
    tally = [[0] * 26 for _ in range(n)]
    cyclic = False

    def visit(v: int) -> None:
        nonlocal cyclic
        visited[v] = True
        for w in out[v]:
            if visited[w]:
                cyclic = True
            else:
                visit(w)
            tally[v] = [x if x > y else y for x, y in zip(tally[v], tally[w])]
        tally[v][ord(colors[v]) - 97] += 1

    for v in range(n):
        if not visited[v]:
            visit(v)
    if cyclic:
        return -1
    return max(max(row) for row in tally)
