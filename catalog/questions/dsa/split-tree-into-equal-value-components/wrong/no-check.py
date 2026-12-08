def component_value(nums: list[int], edges: list[list[int]]) -> int:
    n = len(nums)
    total = sum(nums)
    neighbors = [[] for _ in range(n)]
    for a, b in edges:
        neighbors[a].append(b)
        neighbors[b].append(a)

    parent = [-1] * n
    order = []
    seen = [False] * n
    seen[0] = True
    todo = [0]
    while todo:
        v = todo.pop()
        order.append(v)
        for u in neighbors[v]:
            if not seen[u]:
                seen[u] = True
                parent[u] = v
                todo.append(u)

    best = 0
    for pieces in range(1, n + 1):
        if total % pieces != 0:
            continue
        target = total // pieces
        left = nums[:]
        cuts = 0
        for v in reversed(order):
            if left[v] == target:
                cuts += 1
                left[v] = 0
            if parent[v] != -1:
                left[parent[v]] += left[v]
        best = max(best, cuts - 1)
    return best
