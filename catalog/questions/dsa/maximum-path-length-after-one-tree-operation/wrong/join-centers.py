def tree_diameter(edges):
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    def farthest(start):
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


def longest_path_after_one_operation(first_edges, second_edges):
    # Wrong on purpose: joins the two centers, as the minimum-diameter merge does.
    return (tree_diameter(first_edges) + 1) // 2 + (tree_diameter(second_edges) + 1) // 2 + 1
