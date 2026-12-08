from collections import deque


def reachable_counts(n: int, sources: list[int], targets: list[int]) -> list[int]:
    adj = [[] for _ in range(n)]
    for u, v in zip(sources, targets):
        adj[u].append(v)
    result = []
    for start in range(n):
        # A fresh visited list for each start, so every count is independent.
        seen = [False] * n
        seen[start] = True
        queue = deque([start])
        count = 0
        while queue:
            node = queue.popleft()
            count += 1
            for nxt in adj[node]:
                if not seen[nxt]:
                    seen[nxt] = True
                    queue.append(nxt)
        result.append(count)
    return result
