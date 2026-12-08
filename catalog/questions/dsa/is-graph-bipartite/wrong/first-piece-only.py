from collections import deque


def is_bipartite(graph: list[list[int]]) -> bool:
    # Wrong on purpose: colours only the piece that holds node 0, so the other pieces are never checked.
    n = len(graph)
    colour = [-1] * n
    colour[0] = 0
    queue = deque([0])
    while queue:
        u = queue.popleft()
        for v in graph[u]:
            if colour[v] == -1:
                colour[v] = 1 - colour[u]
                queue.append(v)
            elif colour[v] == colour[u]:
                return False
    return True
