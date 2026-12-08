from collections import deque


def min_security_level(n: int, edges: list[list[int]], u: int, v: int) -> int:
    # Wrong on purpose: every edge is also added in the reverse direction.
    adj = [[] for _ in range(n)]
    for a, b, level in edges:
        adj[a].append((b, level))
        adj[b].append((a, level))

    def reachable(clearance: int) -> bool:
        seen = [False] * n
        seen[u] = True
        queue = deque([u])
        while queue:
            x = queue.popleft()
            if x == v:
                return True
            for y, level in adj[x]:
                if level < clearance and not seen[y]:
                    seen[y] = True
                    queue.append(y)
        return False

    hi = 10**9 + 1
    if not reachable(hi):
        return -1
    lo = 0
    while lo < hi:
        mid = (lo + hi) // 2
        if reachable(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo
