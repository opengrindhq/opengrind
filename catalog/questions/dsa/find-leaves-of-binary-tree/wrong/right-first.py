def find_leaves(root):
    # Wrong on purpose: visits the right side first, so leaves in one round come out right to left.
    groups = []

    def height(node):
        if node is None:
            return -1
        right = height(node.right)
        left = height(node.left)
        h = max(left, right) + 1
        if h == len(groups):
            groups.append([])
        groups[h].append(node.val)
        return h

    height(root)
    return groups
