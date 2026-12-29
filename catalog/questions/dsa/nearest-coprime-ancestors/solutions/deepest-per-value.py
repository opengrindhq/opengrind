from math import gcd

# COPRIME[x] lists the values from 1 to 50 that are coprime with x.
COPRIME = [[y for y in range(1, 51) if gcd(x, y) == 1] for x in range(51)]


def get_coprimes(nums: list[int], edges: list[list[int]]) -> list[int]:
    n = len(nums)
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    answer = [-1] * n
    parent = [-1] * n
    depth = [0] * n
    # deepest[value] is the deepest node on the current path that holds that value.
    deepest = [-1] * 51
    saved = [-1] * n
    stack = [0]
    while stack:
        v = stack.pop()
        if v < 0:
            node = ~v
            deepest[nums[node]] = saved[node]
            continue
        x = nums[v]
        coprime = COPRIME[x]
        near = [deepest[y] for y in coprime if deepest[y] != -1]
        best = max(near, key=depth.__getitem__, default=-1)
        answer[v] = best
        saved[v] = deepest[x]
        deepest[x] = v
        stack.append(~v)
        for w in adj[v]:
            if w != parent[v]:
                parent[w] = v
                depth[w] = depth[v] + 1
                stack.append(w)
    return answer
