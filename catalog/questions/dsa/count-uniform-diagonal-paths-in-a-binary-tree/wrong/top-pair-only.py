def count_uniform_diagonals(root):
    # Wrong on purpose: only checks that the top two nodes of each diagonal match.
    count = 0
    starts = [root] if root is not None else []
    while starts:
        start = starts.pop()
        if start.right is not None and start.right.val == start.val:
            count += 1
        node = start
        while node is not None:
            if node.left is not None:
                starts.append(node.left)
            node = node.right
    return count
