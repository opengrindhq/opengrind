import sys


def count_strong_components(n: int, edges: list[list[int]]) -> int:
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 2 * n + 1000))
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
    index = [-1] * n
    low = [0] * n
    on_stack = [False] * n
    stack = []
    timer = 0
    count = 0

    def visit(v: int) -> None:
        nonlocal timer, count
        index[v] = low[v] = timer
        timer += 1
        stack.append(v)
        on_stack[v] = True
        for to in adj[v]:
            if index[to] == -1:
                visit(to)
                low[v] = min(low[v], low[to])
            elif on_stack[to]:
                low[v] = min(low[v], index[to])
        if low[v] == index[v]:
            count += 1
            while True:
                w = stack.pop()
                on_stack[w] = False
                if w == v:
                    break

    for v in range(n):
        if index[v] == -1:
            visit(v)
    return count
