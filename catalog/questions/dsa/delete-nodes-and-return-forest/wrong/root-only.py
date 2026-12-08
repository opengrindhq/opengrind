def del_nodes(root, to_delete):
    # Wrong on purpose: cuts the deleted nodes out but returns only the tree that holds the root.
    delete = set(to_delete)

    def cut(node):
        if node is None:
            return None
        node.left = cut(node.left)
        node.right = cut(node.right)
        if node.val not in delete:
            return node
        return None

    top = cut(root)
    return [top] if top is not None else []
