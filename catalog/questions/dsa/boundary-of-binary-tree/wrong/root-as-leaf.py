def boundary_of_binary_tree(root):
    # Wrong on purpose: collects leaves from the root itself, so a tree with one node counts its root twice.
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

    collect(root)

    right = []
    node = root.right
    while node is not None and (node.left is not None or node.right is not None):
        right.append(node.val)
        node = node.right if node.right is not None else node.left
    result.extend(reversed(right))
    return result
