def is_subtree(root, sub_root):
    # Wrong on purpose: a missing child on either side counts as a match.
    def same(start, sub):
        waiting = [(start, sub)]
        while waiting:
            x, y = waiting.pop()
            if x is None or y is None:
                continue
            if x.val != y.val:
                return False
            waiting.append((x.left, y.left))
            waiting.append((x.right, y.right))
        return True

    nodes = [root] if root is not None else []
    while nodes:
        start = nodes.pop()
        if same(start, sub_root):
            return True
        for child in (start.left, start.right):
            if child is not None:
                nodes.append(child)
    return False
