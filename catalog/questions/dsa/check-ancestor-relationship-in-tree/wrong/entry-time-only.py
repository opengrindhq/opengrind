def is_ancestor(parent: list[int], xs: list[int], ys: list[int]) -> list[bool]:
    # Wrong on purpose: compares entry times only, so an earlier node in another branch looks like an ancestor.
    n = len(parent)
    children = [[] for _ in range(n)]
    root = -1
    for v, p in enumerate(parent):
        if p == -1:
            root = v
        else:
            children[p].append(v)
    tin = [0] * n
    timer = 0
    stack = [root]
    while stack:
        v = stack.pop()
        tin[v] = timer
        timer += 1
        stack.extend(children[v])
    answer = []
    for x, y in zip(xs, ys):
        first = tin[x]
        at = tin[y]
        answer.append(first <= at)
    return answer
