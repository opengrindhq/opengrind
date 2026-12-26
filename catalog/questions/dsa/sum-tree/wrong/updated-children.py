def sum_tree(root):
    # Wrong on purpose: each parent reads its children after they have been written over.
    def fix(node):
        if node is None:
            return
        fix(node.left)
        fix(node.right)
        left = node.left.val if node.left is not None else 0
        right = node.right.val if node.right is not None else 0
        total = left + right
        node.val = total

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
