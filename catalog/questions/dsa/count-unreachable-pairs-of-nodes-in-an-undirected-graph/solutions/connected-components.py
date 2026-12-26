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
            group = []
            stack = [i]
            while stack:
                node = stack.pop()
                group.append(node)
                for neighbor in adj[node]:
                    if not visited[neighbor]:
                        visited[neighbor] = True
                        stack.append(neighbor)

            component_size = len(group)
            remaining_nodes -= component_size
            # Pairs with groups found earlier were counted then, so multiply by the nodes still left.
            new_pairs = component_size * remaining_nodes
            unreachable_pairs += new_pairs

    return unreachable_pairs
