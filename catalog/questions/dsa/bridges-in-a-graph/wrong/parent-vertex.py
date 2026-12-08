import sys


def find_bridges(n: int, edges: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: the walk skips the parent by vertex, so a second edge to the parent is ignored.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 2 * n + 1000))
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    tin = [-1] * n
    low = [0] * n
    found = []
    timer = 0

    def visit(v: int, parent: int) -> None:
        nonlocal timer
        tin[v] = low[v] = timer
        timer += 1
        for to in adj[v]:
            if to == parent:
                continue
            if tin[to] != -1:
                low[v] = min(low[v], tin[to])
            else:
                visit(to, v)
                low[v] = min(low[v], low[to])
                if low[to] > tin[v]:
                    found.append([min(v, to), max(v, to)])

    visit(0, -1)
    found.sort()
    return found
