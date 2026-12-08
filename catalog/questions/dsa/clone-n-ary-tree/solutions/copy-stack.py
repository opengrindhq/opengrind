def clone_tree(root):
    if root is None:
        return None
    copy_root = Node(root.val, [])
    stack = [(root, copy_root)]
    while stack:
        original, copy = stack.pop()
        for child in original.children:
            child_copy = Node(child.val, [])
            copy.children.append(child_copy)
            stack.append((child, child_copy))
    return copy_root
