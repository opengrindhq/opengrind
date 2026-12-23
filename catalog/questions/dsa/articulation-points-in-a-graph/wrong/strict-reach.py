import sys


def find_articulation_points(n: int, edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: a child counts only when its reach is strictly greater than the vertex's number.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 2 * n + 1000))
    adj = [[] for _ in range(n)]
    for idx, (a, b) in enumerate(edges):
        adj[a].append((b, idx))
        adj[b].append((a, idx))
    tin = [-1] * n
    low = [0] * n
    is_cut = [False] * n
    timer = 0

    def visit(v: int, parent_edge: int, is_root: bool) -> None:
        nonlocal timer
        tin[v] = low[v] = timer
        timer += 1
        children = 0
        for to, idx in adj[v]:
            if idx == parent_edge:
                continue
            if tin[to] != -1:
                low[v] = min(low[v], tin[to])
            else:
                children += 1
                visit(to, idx, False)
                low[v] = min(low[v], low[to])
                if not is_root and low[to] > tin[v]:
                    is_cut[v] = True
        if is_root and children >= 2:
            is_cut[v] = True

    for v in range(n):
        if tin[v] == -1:
            visit(v, -1, True)
    result = [v for v in range(n) if is_cut[v]]
    return result or [-1]
