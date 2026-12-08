def lowest_common_ancestor(root, nodes):
    # Only the first two listed nodes are considered.
    a = nodes[0]
    b = nodes[1] if len(nodes) > 1 else nodes[0]

    def find(node):
        if node is None:
            return None
        if node.val in (a, b):
            return node
        left, right = find(node.left), find(node.right)
        if left and right:
            return node
        return left or right

    return find(root).val
