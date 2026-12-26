import sys


def find_bridges(n: int, edges: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: the walk skips every edge to the vertex it came from, so a second copy of that edge is ignored.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 2 * n + 1000))
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    tin = [-1] * n
    low = [-1] * n
    found = []
    timer = 0

    def visit(v: int, parent: int) -> None:
        nonlocal timer
        tin[v] = low[v] = reach = timer  # reach: the smallest number this part can get back to
        timer += 1
        for to in adj[v]:
            if to == parent:
                continue
            if tin[to] != -1:
                low[v] = reach = min(reach, tin[to])
            else:
                visit(to, v)
                low[v] = reach = min(reach, low[to])
                if low[to] > tin[v]:
                    found.append([min(v, to), max(v, to)])

    visit(0, -1)
    found.sort()
    return found
