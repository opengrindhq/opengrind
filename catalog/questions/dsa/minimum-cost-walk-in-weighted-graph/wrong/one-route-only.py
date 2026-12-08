from collections import deque


def minimum_cost(n: int, edges: list[list[int]], query: list[list[int]]) -> list[int]:
    # Wrong on purpose: the cost is the AND of the links on one shortest route, ignoring links a walk could detour through.
    adj = [[] for _ in range(n)]
    for u, v, w in edges:
        adj[u].append((v, w))
        adj[v].append((u, w))
    answers = []
    for s, t in query:
        parent = {s: None}
        queue = deque([s])
        while queue:
            x = queue.popleft()
            for y, w in adj[x]:
                if y not in parent:
                    parent[y] = (x, w)
                    queue.append(y)
        if t not in parent:
            answers.append(-1)
            continue
        cost = (1 << 17) - 1
        cur = t
        while parent[cur] is not None:
            prev, w = parent[cur]
            cost &= w
            cur = prev
        answers.append(cost)
    return answers
