def validate_binary_tree_nodes(n: int, left_child: list[int], right_child: list[int]) -> bool:
    parents = [0] * n
    for child in left_child + right_child:
        if child != -1:
            parents[child] += 1
    if max(parents) > 1:
        return False
    roots = [i for i in range(n) if parents[i] == 0]
    if len(roots) != 1:
        return False
    seen = 0
    stack = [roots[0]]
    while stack:
        node = stack.pop()
        seen += 1
        for child in (left_child[node], right_child[node]):
            if child != -1:
                stack.append(child)
    return seen == n
