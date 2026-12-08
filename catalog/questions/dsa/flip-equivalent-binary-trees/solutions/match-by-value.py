def flip_equiv(root1, root2):
    # Values are all different within a tree, so each child has one possible partner: the child with the same value.
    def val(node):
        return None if node is None else node.val

    if root1 is None or root2 is None:
        return root1 is root2
    if root1.val != root2.val:
        return False
    if val(root1.left) == val(root2.left) and val(root1.right) == val(root2.right):
        pairs = ((root1.left, root2.left), (root1.right, root2.right))
    elif val(root1.left) == val(root2.right) and val(root1.right) == val(root2.left):
        pairs = ((root1.left, root2.right), (root1.right, root2.left))
    else:
        return False
    return all(flip_equiv(x, y) for x, y in pairs)
