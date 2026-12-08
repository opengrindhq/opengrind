def prune_tree(root):
    # Wrong on purpose: only the zero leaves the tree starts with are removed, in one walk.
    zero_leaves = set()

    def find(node):
        if node is None:
            return
        if node.left is None and node.right is None and node.val == 0:
            zero_leaves.add(id(node))
        find(node.left)
        find(node.right)

    def walk(node):
        if node is None or id(node) in zero_leaves:
            return None
        node.left = walk(node.left)
        node.right = walk(node.right)
        return node

    find(root)
    return walk(root)
