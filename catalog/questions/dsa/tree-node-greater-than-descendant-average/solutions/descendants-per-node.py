def is_stable(values: list[int], parent: list[int]) -> str:
    n = len(values)
    children = [[] for _ in range(n)]
    for i, p in enumerate(parent):
        if p != -1:
            children[p].append(i)
    for u in range(n):
        total = 0
        count = 0
        stack = list(children[u])
        while stack:
            v = stack.pop()
            total += values[v]
            count += 1
            stack.extend(children[v])
        if count > 0 and values[u] * count <= total:
            return "UNSTABLE"
    return "STABLE"
