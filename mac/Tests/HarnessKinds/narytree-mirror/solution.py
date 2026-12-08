def mirror(root):
    if root is not None:
        root.children.reverse()
        for c in root.children:
            mirror(c)
    return root
