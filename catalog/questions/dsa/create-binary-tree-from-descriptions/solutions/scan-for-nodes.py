def create_binary_tree(descriptions: list[list[int]]) -> TreeNode:
    nodes = []  # every node built so far, in the order they were made
    children = []

    def find(value: int) -> TreeNode:
        for i in range(len(nodes)):
            if nodes[i].val == value:
                return nodes[i]
        node = TreeNode(value, None, None)
        nodes.append(node)
        return node

    for parent, child, is_left in descriptions:
        p = find(parent)
        c = find(child)
        if is_left == 1:
            p.left = c
        else:
            p.right = c
        children.append(child)
    # The root is the one value that never appears as a child.
    for node in nodes:
        if node.val not in children:
            return node
    return None
