from collections import deque
from math import gcd


def get_coprimes(nums: list[int], edges: list[list[int]]) -> list[int]:
    n = len(nums)
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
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

    answer = []
    for i in range(n):
        found = -1
        p = parent[i]
        while p != -1:
            if gcd(nums[i], nums[p]) == 1:
                found = p
                break
            p = parent[p]
        answer.append(found)
    return answer
