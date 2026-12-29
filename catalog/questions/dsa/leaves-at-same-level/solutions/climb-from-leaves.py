def leaves_same_level(values: list[int]) -> bool:
    n = len(values)
    reals = [j for j in range(n) if values[j] != -1]
    leaf_depths = set()
    for k in range(len(reals)):
        left, right = 2 * k + 1, 2 * k + 2
        no_left = left >= n or values[left] == -1
        no_right = right >= n or values[right] == -1
        is_leaf = no_left and no_right
        if is_leaf:
            leaf = reals[k]
            entry = leaf
            steps = 0
            while entry != 0:
                parent = (entry - 1) // 2
                entry = reals[parent]
                steps += 1
            leaf_depths.add(steps)
    return len(leaf_depths) == 1
