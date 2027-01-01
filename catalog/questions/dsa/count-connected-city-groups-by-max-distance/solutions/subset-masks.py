from collections import deque


def count_connected_groups(n: int, edges: list[list[int]]) -> list[int]:
    adj = [[] for _ in range(n + 1)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    # dist[a][b]: the number of roads between cities a and b. Row 0 and column 0 are unused.
    dist = [[-1] * (n + 1) for _ in range(n + 1)]
    for start in range(1, n + 1):
        dist[start][start] = 0
        queue = deque([start])
        while queue:
            x = queue.popleft()
            for y in adj[x]:
                if dist[start][y] < 0:
                    dist[start][y] = dist[start][x] + 1
                    queue.append(y)
    answer = [0] * (n - 1)
    for mask in range(1, 1 << n):
        # Bit city - 1 of mask is set when the city is in the group.
        group = [city for city in range(1, n + 1) if mask >> (city - 1) & 1]
        size = len(group)
        if size < 2:
            continue
        inside = sum(1 for u, v in edges if mask >> (u - 1) & 1 and mask >> (v - 1) & 1)
        # The roads form no loop, so each road inside the group joins two of its pieces.
        pieces = size - inside
        if pieces != 1:
            continue
        spread = max(dist[a][b] for a in group for b in group)
        answer[spread - 1] += 1
    return answer
