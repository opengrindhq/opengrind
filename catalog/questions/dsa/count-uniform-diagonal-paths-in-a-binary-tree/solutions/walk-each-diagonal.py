def count_uniform_diagonals(root):
    count = 0
    starts = [root] if root is not None else []
    while starts:
        start = starts.pop()
        uniform = True
        length = 0
        node = start
        while node is not None:
            length += 1
            if node.val != start.val:
                uniform = False
            if node.left is not None:
                starts.append(node.left)
            node = node.right
        if uniform and length >= 2:
            count += 1
    return count
