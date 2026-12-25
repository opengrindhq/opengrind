def subtree_with_all_deepest(root):
    # Returns (height, top): the nodes on the longest way down from node, and the root of the
    # smallest subtree that holds all the deepest nodes at or below node.
    def walk(node):
        if node is None:
            return 0, None
        left_height, left_top = walk(node.left)
        right_height, right_top = walk(node.right)
        if left_height > right_height:
            top = left_top
        elif right_height > left_height:
            top = right_top
        else:
            # Both sides reach the same depth, so only this node holds all the deepest nodes.
            top = node
        height = 1 + max(left_height, right_height)
        return height, top

    return walk(root)[1]
