def count_pairs(n: int, edges: list[list[int]]) -> int:
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)

    visited = [False] * n
    unreachable_pairs = 0
    remaining_nodes = n

    for i in range(n):
        if not visited[i]:
            visited[i] = True
            component_size = 0
            stack = [i]
            while stack:
                node = stack.pop()
                component_size += 1
                for neighbor in adj[node]:
                    if not visited[neighbor]:
                        visited[neighbor] = True
                        stack.append(neighbor)

            remaining_nodes -= component_size
            unreachable_pairs += component_size * remaining_nodes

    return unreachable_pairs
