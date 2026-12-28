def height_after_deletions(parent: list[int], deleted: list[int]) -> int:
    n = len(parent)
    gone = [False] * n
    for d in deleted:
        gone[d] = True
    children = [[] for _ in range(n)]
    for i in range(1, n):
        children[parent[i]].append(i)
    best = 0
    stack = [(0, 1)]
    while stack:
        v, count = stack.pop()
        best = max(best, count)
        for c in children[v]:
            passed = count if gone[c] else count + 1
            stack.append((c, passed))
    return best
