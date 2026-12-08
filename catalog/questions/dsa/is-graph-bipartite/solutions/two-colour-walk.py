from collections import deque


def is_bipartite(graph: list[list[int]]) -> bool:
    n = len(graph)
    colour = [-1] * n
    for start in range(n):
        if colour[start] != -1:
            continue
        # Each separate piece of the network starts with its own first colour.
        colour[start] = 0
        queue = deque([start])
        while queue:
            u = queue.popleft()
            for v in graph[u]:
                if colour[v] == -1:
                    colour[v] = 1 - colour[u]
                    queue.append(v)
                elif colour[v] == colour[u]:
                    return False
    return True
