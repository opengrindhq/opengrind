def leaves_same_level(values: list[int]) -> bool:
    n = len(values)
    reals = [j for j in range(n) if values[j] != -1]
    depth = [0] * n
    for k in range(1, len(reals)):
        j = reals[k]
        depth[j] = depth[reals[(j - 1) // 2]] + 1
    leaf_depths = set()
    for k, j in enumerate(reals):
        left, right = 2 * k + 1, 2 * k + 2
        if (left >= n or values[left] == -1) and (right >= n or values[right] == -1):
            leaf_depths.add(depth[j])
    return len(leaf_depths) == 1
