def height_after_deletions(parent: list[int], deleted: list[int]) -> int:
    n = len(parent)
    gone = [False] * n
    for v in deleted:
        gone[v] = True
    best = 0
    for v in range(n):
        if gone[v]:
            continue
        count, u = 0, v
        while u != -1:
            if not gone[u]:
                count += 1
            u = parent[u]
        best = max(best, count)
    return best
