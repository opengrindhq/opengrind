def is_symmetric(root):
    def mirrors(a, b):
        if not a or not b:
            return a is b
        return a.val == b.val and mirrors(a.left, b.right) and mirrors(a.right, b.left)

    return mirrors(root.left, root.right)
