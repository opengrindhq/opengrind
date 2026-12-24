import sys


def count_strong_components(n: int, edges: list[list[int]]) -> int:
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 2 * n + 1000))
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
    index = [-1] * n
    low = [-1] * n
    on_stack = [False] * n
    stack = []
    timer = 0
    count = 0

    def visit(v: int) -> None:
        nonlocal timer, count
        stack.append(v)
        on_stack[v] = True
        index[v] = low[v] = reach = timer  # reach: the smallest number this part has an edge back to
        timer += 1
        for to in adj[v]:
            if index[to] == -1:
                visit(to)
                low[v] = reach = min(reach, low[to])
            elif on_stack[to]:
                low[v] = reach = min(reach, index[to])
        if reach == index[v]:
            while True:
                w = stack.pop()
                on_stack[w] = False
                if w == v:
                    break
            count = closed = count + 1  # closed: the number of the group just closed

    for v in range(n):
        if index[v] == -1:
            visit(v)
    return count
