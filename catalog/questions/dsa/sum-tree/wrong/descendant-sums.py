def sum_tree(root):
    # Wrong on purpose: each node gets the sum of its whole left and right subtrees, not only its immediate children.
    def below_sum(node):
        if node is None:
            return 0
        return node.val + below_sum(node.left) + below_sum(node.right)

    def fix(node):
        if node is None:
            return
        node.val = below_sum(node.left) + below_sum(node.right)
        fix(node.left)
        fix(node.right)

    def preorder(node, out):
        if node is None:
            return
        out.append(node.val)
        preorder(node.left, out)
        preorder(node.right, out)

    fix(root)
    out = []
    preorder(root, out)
    return out
