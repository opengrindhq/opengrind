def flip_equiv(root1, root2):
    # A node's form is its value and the sorted forms of its two children. A missing child has the empty form.
    # Sorting the children removes every flip, so equal forms mean the trees are flip equivalent.
    def form(node):
        if node is None:
            return ()
        first, second = sorted([form(node.left), form(node.right)])
        return (node.val, (first, second))

    return form(root1) == form(root2)
