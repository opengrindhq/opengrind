def leaf_similar(root1, root2):
    # Wrong on purpose: compares the values of every node in order, not only the leaves.
    def values(node, out):
        if node is None:
            return out
        out.append(node.val)
        values(node.left, out)
        values(node.right, out)
        return out

    return values(root1, []) == values(root2, [])
