def count_pairs_of_connectable_servers(edges: list[list[int]], signal_speed: int) -> list[int]:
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
            # Servers behind this cable whose distance from the center is a multiple of the signal speed.
            group = 0
            stack = [(first, center, w)]
            while stack:
                v, parent, dist = stack.pop()
                rest = dist % signal_speed
                if rest == 0:
                    group += 1
                for u, wu in adj[v]:
                    if u != parent:
                        stack.append((u, v, dist + wu))
            total += group
            squares += group * group
        # Pairs with one server behind each of two different cables.
        answer[center] = (total * total - squares) // 2
    return answer
