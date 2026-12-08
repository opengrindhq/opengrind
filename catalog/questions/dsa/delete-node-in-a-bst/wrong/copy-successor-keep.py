def delete_node(root, key):
    # Wrong on purpose: copies the successor's value up but leaves the successor in the tree.
    if root is None:
        return None
    if key < root.val:
        root.left = delete_node(root.left, key)
        return root
    if key > root.val:
        root.right = delete_node(root.right, key)
        return root
    if root.left is None:
        return root.right
    if root.right is None:
        return root.left
    successor = root.right
    while successor.left is not None:
        successor = successor.left
    root.val = successor.val
    return root
