import sys


def find_articulation_points(n: int, edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: the start of a walk is never judged at all.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 2 * n + 1000))
    adj = [[] for _ in range(n)]
    for idx, (a, b) in enumerate(edges):
        adj[a].append((b, idx))
        adj[b].append((a, idx))
    tin = [-1] * n
    low = [-1] * n
    is_cut = [False] * n
    timer = 0

    def visit(v: int, parent_edge: int, is_root: bool) -> None:
        nonlocal timer
        tin[v] = low[v] = timer
        timer += 1
        for to, idx in adj[v]:
            if idx == parent_edge:
                continue
            if tin[to] != -1:
                low[v] = min(low[v], tin[to])
            else:
                visit(to, idx, False)
                if not is_root and low[to] >= tin[v]:
                    is_cut[v] = True
                low[v] = min(low[v], low[to])

    for v in range(n):
        if tin[v] == -1:
            visit(v, -1, True)
    result = [v for v in range(n) if is_cut[v]]
    return result or [-1]
