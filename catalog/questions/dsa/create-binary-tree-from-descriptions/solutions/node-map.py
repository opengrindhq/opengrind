def create_binary_tree(descriptions: list[list[int]]) -> TreeNode:
    nodes = {}
    has_parent = set()
    for parent, child, is_left in descriptions:
        if parent not in nodes:
            nodes[parent] = TreeNode(parent, None, None)
        if child not in nodes:
            nodes[child] = TreeNode(child, None, None)
        if is_left == 1:
            nodes[parent].left = nodes[child]
        else:
            nodes[parent].right = nodes[child]
        has_parent.add(child)
    # The root is the one value that never appears as a child.
    for value, node in nodes.items():
        if value not in has_parent:
            return node
    return None
