def is_ancestor(parent: list[int], xs: list[int], ys: list[int]) -> list[bool]:
    n = len(parent)
    children = [[] for _ in range(n)]
    root = -1
    for v, p in enumerate(parent):
        if p == -1:
            root = v
        else:
            children[p].append(v)
    tin = [0] * n
    tout = [0] * n
    timer = 0
    stack = [(root, False)]
    while stack:
        v, done = stack.pop()
        if done:
            tout[v] = timer
            continue
        tin[v] = timer
        timer += 1
        stack.append((v, True))
        for c in children[v]:
            stack.append((c, False))
    answer = []
    for x, y in zip(xs, ys):
        first, end = tin[x], tout[x]
        at = tin[y]
        inside = first <= at < end
        answer.append(inside)
    return answer
