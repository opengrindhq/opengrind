def find_leaves(root):
    groups = []

    def height(node):
        if node is None:
            return -1
        h = max(height(node.left), height(node.right)) + 1
        if h == len(groups):
            groups.append([])
        groups[h].append(node.val)
        return h

    height(root)
    return groups
