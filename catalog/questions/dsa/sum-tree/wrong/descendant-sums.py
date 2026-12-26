def sum_tree(root):
    # Wrong on purpose: each node gets everything below it, not only its two children.
    def below_sum(node):
        if node is None:
            return 0
        return node.val + below_sum(node.left) + below_sum(node.right)

    def fix(node):
        if node is None:
            return
        left = below_sum(node.left)
        right = below_sum(node.right)
        total = left + right
        node.val = total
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
