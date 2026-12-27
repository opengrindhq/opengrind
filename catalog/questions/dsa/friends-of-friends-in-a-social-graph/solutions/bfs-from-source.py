from collections import deque


def friends_of_friends(users: int, left: list[int], right: list[int], source: int) -> list[int]:
    adj = [[] for _ in range(users)]
    for a, b in zip(left, right):
        adj[a].append(b)
        adj[b].append(a)
    dist = [-1] * users
    dist[source] = 0
    queue = deque([source])
    while queue:
        u = queue.popleft()
        for v in adj[u]:
            if dist[v] == -1:
                dist[v] = dist[u] + 1
                queue.append(v)
    result = []
    for user in range(users):
        if dist[user] == 2:
            result.append(user)
    return result
