from collections import deque


def find_shortest_cycle(n: int, edges: list[list[int]]) -> int:
    adjacency = [[] for _ in range(n)]
    for u, v in edges:
        adjacency[u].append(v)
        adjacency[v].append(u)
    best = None
    for source in range(n):
        distance = [-1] * n
        came_from = [-1] * n
        distance[source] = 0
        queue = deque([source])
        while queue:
            u = queue.popleft()
            for v in adjacency[u]:
                if distance[v] == -1:
                    distance[v] = distance[u] + 1
                    came_from[v] = u
                    queue.append(v)
                elif v != came_from[u]:
                    # Two routes from the source meet at this edge, so together they close a cycle.
                    length = distance[u] + distance[v] + 1
                    if best is None or length < best:
                        best = length
    return -1 if best is None else best
