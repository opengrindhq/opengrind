def del_nodes(root, to_delete):
    deleted = set(to_delete)
    forest = []

    def cut(node):
        # Returns the node if it survives, otherwise None. Surviving children of a deleted node join the forest.
        if node is None:
            return None
        node.left = cut(node.left)
        node.right = cut(node.right)
        gone = node.val in deleted
        if gone:
            if node.left is not None:
                forest.append(node.left)
            if node.right is not None:
                forest.append(node.right)
        kept = None if gone else node
        return kept

    top = cut(root)
    if top is not None:
        forest.append(top)
    return forest
