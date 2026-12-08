def boundary_of_binary_tree(root):
    if root is None:
        return []
    result = [root.val]

    node = root.left
    while node is not None and (node.left is not None or node.right is not None):
        result.append(node.val)
        node = node.left if node.left is not None else node.right

    def collect(node):
        if node is None:
            return
        if node.left is None and node.right is None:
            result.append(node.val)
            return
        collect(node.left)
        collect(node.right)

    collect(root.left)
    collect(root.right)

    right = []
    node = root.right
    while node is not None and (node.left is not None or node.right is not None):
        right.append(node.val)
        node = node.right if node.right is not None else node.left
    result.extend(reversed(right))
    return result
