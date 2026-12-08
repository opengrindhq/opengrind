def is_same_tree(p, q):
    # Wrong on purpose: compares only the order of values, not the shape.
    def inorder(node, out):
        if node:
            inorder(node.left, out)
            out.append(node.val)
            inorder(node.right, out)
        return out
    return inorder(p, []) == inorder(q, [])
