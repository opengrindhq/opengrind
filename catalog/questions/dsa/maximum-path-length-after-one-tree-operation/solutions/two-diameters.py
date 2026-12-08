def tree_diameter(edges: list[list[int]]) -> int:
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    def farthest(start: int) -> tuple[int, int]:
        dist = [-1] * n
        dist[start] = 0
        stack = [start]
        far = start
        while stack:
            u = stack.pop()
            for v in adj[u]:
                if dist[v] < 0:
                    dist[v] = dist[u] + 1
                    stack.append(v)
                    if dist[v] > dist[far]:
                        far = v
        return far, dist[far]

    end, _ = farthest(0)
    _, length = farthest(end)
    return length


def longest_path_after_one_operation(first_edges: list[list[int]], second_edges: list[list[int]]) -> int:
    return tree_diameter(first_edges) + tree_diameter(second_edges) + 1
