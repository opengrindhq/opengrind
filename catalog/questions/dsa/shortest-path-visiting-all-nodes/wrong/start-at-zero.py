from collections import deque


def shortest_path_length(graph):
    # Wrong on purpose: the walk is only allowed to begin at node 0.
    n = len(graph)
    full = (1 << n) - 1
    seen = {(0, 1)}
    queue = deque([(0, 1, 0)])
    while queue:
        node, visited, steps = queue.popleft()
        if visited == full:
            return steps
        for nxt in graph[node]:
            next_visited = visited | (1 << nxt)
            if (nxt, next_visited) not in seen:
                seen.add((nxt, next_visited))
                queue.append((nxt, next_visited, steps + 1))
    return -1
