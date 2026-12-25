import sys


def find_bridges(n: int, edges: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: an edge is called a bridge even when the low below it equals the number of the vertex above.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 2 * n + 1000))
    adj = [[] for _ in range(n)]
    for idx, (a, b) in enumerate(edges):
        adj[a].append((b, idx))
        adj[b].append((a, idx))
    tin = [-1] * n
    low = [-1] * n
    found = []
    timer = 0

    def visit(v: int, parent_edge: int) -> None:
        nonlocal timer
        tin[v] = low[v] = reach = timer  # reach: the smallest number this part can get back to
        timer += 1
        for to, idx in adj[v]:
            if idx == parent_edge:
                continue
            if tin[to] != -1:
                low[v] = reach = min(reach, tin[to])
            else:
                visit(to, idx)
                low[v] = reach = min(reach, low[to])
                if low[to] >= tin[v]:
                    found.append([min(v, to), max(v, to)])

    visit(0, -1)
    found.sort()
    return found
