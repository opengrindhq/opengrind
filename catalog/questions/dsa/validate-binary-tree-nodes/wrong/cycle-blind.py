def validate_binary_tree_nodes(n: int, left_child: list[int], right_child: list[int]) -> bool:
    # Wrong on purpose: checks the parent counts but never checks that the root reaches every node.
    parents = [0] * n
    for child in left_child + right_child:
        if child != -1:
            parents[child] += 1
    if max(parents) > 1:
        return False
    return parents.count(0) == 1
