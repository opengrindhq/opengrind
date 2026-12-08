def is_subtree(root, sub_root):
    def same(a, b):
        pending = [(a, b)]
        while pending:
            x, y = pending.pop()
            if x is None or y is None:
                if x is not y:
                    return False
                continue
            if x.val != y.val:
                return False
            pending.append((x.left, y.left))
            pending.append((x.right, y.right))
        return True

    nodes = [root] if root is not None else []
    while nodes:
        node = nodes.pop()
        if same(node, sub_root):
            return True
        for child in (node.left, node.right):
            if child is not None:
                nodes.append(child)
    return False
