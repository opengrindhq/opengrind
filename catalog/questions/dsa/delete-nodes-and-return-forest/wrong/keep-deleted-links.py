def del_nodes(root, to_delete):
    # Wrong on purpose: a surviving node keeps its link to a child that was deleted.
    delete = set(to_delete)
    forest = []

    def cut(node):
        if node is None:
            return None
        left = cut(node.left)
        right = cut(node.right)
        if node.val not in delete:
            return node
        if left is not None:
            forest.append(left)
        if right is not None:
            forest.append(right)
        return None

    top = cut(root)
    if top is not None:
        forest.append(top)
    return forest
