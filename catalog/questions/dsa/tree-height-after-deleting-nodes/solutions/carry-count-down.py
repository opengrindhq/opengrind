def height_after_deletions(parent: list[int], deleted: list[int]) -> int:
    n = len(parent)
    gone = [False] * n
    for v in deleted:
        gone[v] = True
    children = [[] for _ in range(n)]
    for v in range(1, n):
        children[parent[v]].append(v)
    best = 0
    stack = [(0, 1)]
    while stack:
        v, count = stack.pop()
        best = max(best, count)
        for c in children[v]:
            stack.append((c, count if gone[c] else count + 1))
    return best
