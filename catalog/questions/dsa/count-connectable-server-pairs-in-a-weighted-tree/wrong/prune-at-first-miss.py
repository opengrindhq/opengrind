def count_pairs_of_connectable_servers(edges: list[list[int]], signal_speed: int) -> list[int]:
    # Wrong on purpose: a walk stops at the first server whose distance is not a multiple, so servers past it are lost.
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for a, b, w in edges:
        adj[a].append((b, w))
        adj[b].append((a, w))
    answer = [0] * n
    for center in range(n):
        total = 0
        squares = 0
        for first, w in adj[center]:
            group = 0
            stack = [(first, center, w)]
            while stack:
                v, parent, dist = stack.pop()
                if dist % signal_speed != 0:
                    continue
                group += 1
                for u, wu in adj[v]:
                    if u != parent:
                        stack.append((u, v, dist + wu))
            total += group
            squares += group * group
        answer[center] = (total * total - squares) // 2
    return answer
