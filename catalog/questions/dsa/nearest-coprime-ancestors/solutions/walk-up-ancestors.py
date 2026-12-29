from collections import deque
from math import gcd


def get_coprimes(nums: list[int], edges: list[list[int]]) -> list[int]:
    n = len(nums)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    queue = deque([0])
    while queue:
        v = queue.popleft()
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                queue.append(w)

    answer = [-1] * n
    for i in range(n):
        p = parent[i]
        while p != -1:
            shared = gcd(nums[i], nums[p])
            if shared == 1:
                answer[i] = p
                break
            p = parent[p]
    return answer
