def delete_node(root, key):
    # Wrong on purpose: a node with two children is replaced by its left child, so its right subtree is lost.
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
    return root.left
