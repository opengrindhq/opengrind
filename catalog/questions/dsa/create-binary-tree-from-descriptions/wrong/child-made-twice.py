def create_binary_tree(descriptions: list[list[int]]) -> TreeNode:
    # Wrong on purpose: every child gets a new node, even if its value already has one as a parent.
    nodes = {}
    has_parent = set()
    for parent, child, is_left in descriptions:
        if parent not in nodes:
            nodes[parent] = TreeNode(parent, None, None)
        nodes[child] = TreeNode(child, None, None)
        if is_left == 1:
            nodes[parent].left = nodes[child]
        else:
            nodes[parent].right = nodes[child]
        has_parent.add(child)
    for value, node in nodes.items():
        if value not in has_parent:
            return node
    return None
