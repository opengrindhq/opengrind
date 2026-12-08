def find_leaves(root):
    # Wrong on purpose: a node's height follows its left child, and the right child only when there is no left child.
    groups = []

    def height(node):
        if node is None:
            return -1
        left = height(node.left)
        right = height(node.right)
        h = (left if node.left is not None else right) + 1
        if h == len(groups):
            groups.append([])
        groups[h].append(node.val)
        return h

    height(root)
    return groups
