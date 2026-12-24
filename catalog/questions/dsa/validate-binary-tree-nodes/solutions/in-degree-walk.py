def validate_binary_tree_nodes(n: int, left_child: list[int], right_child: list[int]) -> bool:
    parent_count = [0] * n
    for parent in range(n):
        for child in (left_child[parent], right_child[parent]):
            if child != -1:
                parent_count[child] += 1
    if max(parent_count) > 1:
        return False
    roots = [i for i in range(n) if parent_count[i] == 0]
    if len(roots) != 1:
        return False
    root = roots[0]
    stack = [root]
    reached = 0
    while stack:
        node = stack.pop()
        reached += 1
        for child in (left_child[node], right_child[node]):
            if child != -1:
                stack.append(child)
    return reached == n
