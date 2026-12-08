from math import gcd


def get_coprimes(nums: list[int], edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: when the walk leaves a node, its value is never taken back out of the table,
    # so a node from a finished branch can still be picked as an ancestor.
    n = len(nums)
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    coprime = [[y for y in range(1, 51) if gcd(x, y) == 1] for x in range(51)]

    answer = [-1] * n
    parent = [-1] * n
    depth = [0] * n
    deepest = [-1] * 51
    stack = [0]
    while stack:
        v = stack.pop()
        if v < 0:
            continue
        x = nums[v]
        best, best_depth = -1, -1
        for y in coprime[x]:
            u = deepest[y]
            if u != -1 and depth[u] > best_depth:
                best, best_depth = u, depth[u]
        answer[v] = best
        deepest[x] = v
        for w in adj[v]:
            if w != parent[v]:
                parent[w] = v
                depth[w] = depth[v] + 1
                stack.append(w)
    return answer
