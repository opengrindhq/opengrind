from collections import deque


def shortest_path_length(graph):
    # Wrong on purpose: the walk may never step onto a node it has already visited.
    n = len(graph)
    full = (1 << n) - 1
    queue = deque((v, 1 << v, 0) for v in range(n))
    seen = set((v, 1 << v) for v in range(n))
    while queue:
        node, visited, steps = queue.popleft()
        if visited == full:
            return steps
        for nxt in graph[node]:
            if visited & (1 << nxt):
                continue
            next_visited = visited | (1 << nxt)
            if (nxt, next_visited) not in seen:
                seen.add((nxt, next_visited))
                queue.append((nxt, next_visited, steps + 1))
    return -1
