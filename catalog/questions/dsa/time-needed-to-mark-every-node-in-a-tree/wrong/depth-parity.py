from collections import deque


def time_taken(edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: the odd or even rule is read from each node's depth below node 0,
    # not from the node's number.
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    depth = [-1] * n
    depth[0] = 0
    queue = deque([0])
    while queue:
        v = queue.popleft()
        for w in adj[v]:
            if depth[w] < 0:
                depth[w] = depth[v] + 1
                queue.append(w)
    cost = [1 if depth[v] % 2 else 2 for v in range(n)]
    answer = []
    for start in range(n):
        time = [-1] * n
        time[start] = 0
        queue = deque([start])
        while queue:
            v = queue.popleft()
            for w in adj[v]:
                if time[w] < 0:
                    time[w] = time[v] + cost[w]
                    queue.append(w)
        answer.append(max(time))
    return answer
