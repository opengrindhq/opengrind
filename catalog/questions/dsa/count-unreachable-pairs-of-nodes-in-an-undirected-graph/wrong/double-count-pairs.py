def count_pairs(n: int, edges: list[list[int]]) -> int:
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)

    visited = [False] * n
    comp_sizes = []

    for i in range(n):
        if not visited[i]:
            visited[i] = True
            comp_size = 0
            stack = [i]
            while stack:
                node = stack.pop()
                comp_size += 1
                for neighbor in adj[node]:
                    if not visited[neighbor]:
                        visited[neighbor] = True
                        stack.append(neighbor)
            comp_sizes.append(comp_size)

    # Bug: sums size * (n - size) for each component without dividing by 2
    total = 0
    for s in comp_sizes:
        total += s * (n - s)

    return total
