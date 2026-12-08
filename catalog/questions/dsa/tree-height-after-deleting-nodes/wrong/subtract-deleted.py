def height_after_deletions(parent: list[int], deleted: list[int]) -> int:
    # Wrong on purpose: take the height before deletions and subtract how many nodes were deleted.
    best = 0
    for v in range(len(parent)):
        depth, u = 1, v
        while parent[u] != -1:
            u = parent[u]
            depth += 1
        best = max(best, depth)
    return max(1, best - len(deleted))
