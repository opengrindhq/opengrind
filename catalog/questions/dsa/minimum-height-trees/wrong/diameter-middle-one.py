from collections import deque


def find_min_height_trees(n: int, edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: returns one middle node of a longest path, which misses the second centre when the path has an odd number of links.
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    def farthest(start: int) -> tuple[int, dict[int, int]]:
        parent = {start: -1}
        queue = deque([start])
        last = start
        while queue:
            x = queue.popleft()
            last = x
            for y in adj[x]:
                if y not in parent:
                    parent[y] = x
                    queue.append(y)
        return last, parent

    end_a, _ = farthest(0)
    end_b, parent = farthest(end_a)
    path = []
    node = end_b
    while node != -1:
        path.append(node)
        node = parent[node]
    return [path[len(path) // 2]]
