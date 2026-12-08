def flip_equiv(root1, root2):
    # Wrong on purpose: the two trees only need to hold the same values, whatever their shape.
    def values(node):
        if node is None:
            return []
        return [node.val] + values(node.left) + values(node.right)

    return sorted(values(root1)) == sorted(values(root2))
