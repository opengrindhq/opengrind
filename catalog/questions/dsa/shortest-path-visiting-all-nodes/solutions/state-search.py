from collections import deque


def shortest_path_length(graph: list[list[int]]) -> int:
    n = len(graph)
    full = (1 << n) - 1
    # A state is (node we stand on, set of nodes touched so far). Each edge costs one step,
    # so a breadth-first search reaches every state at its shortest distance.
    seen = [[False] * (1 << n) for _ in range(n)]
    queue = deque()
    for v in range(n):
        seen[v][1 << v] = True
        queue.append((v, 1 << v, 0))
    while queue:
        node, visited, steps = queue.popleft()
        if visited == full:
            return steps
        for nxt in graph[node]:
            next_visited = visited | (1 << nxt)
            if not seen[nxt][next_visited]:
                seen[nxt][next_visited] = True
                queue.append((nxt, next_visited, steps + 1))
    return -1
