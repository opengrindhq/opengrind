def find_leaves(root):
    groups = []

    def height(node):
        # A missing child is one below a leaf, so a leaf comes out at 0.
        if node is None:
            return -1
        left = height(node.left)
        right = height(node.right)
        # h: how many rounds pass before this node is a leaf.
        h = max(left, right) + 1
        if h == len(groups):
            groups.append([node.val])
        else:
            groups[h].append(node.val)
        return h

    height(root)
    return groups
