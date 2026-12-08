def reverse_odd_levels(root):
    # Wrong on purpose: swaps the children of every node, so even levels get reversed too.
    def mirror(node):
        if node is None:
            return
        node.left, node.right = node.right, node.left
        mirror(node.left)
        mirror(node.right)

    mirror(root)
    return root
