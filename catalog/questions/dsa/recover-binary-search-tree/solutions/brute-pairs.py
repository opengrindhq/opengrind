def recover_tree(root: TreeNode) -> None:
    nodes = []
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        nodes.append(node)
        stack.append(node.left)
        stack.append(node.right)

    def read_in_order(top):
        read = []
        pending = []
        node = top
        while pending or node is not None:
            while node is not None:
                pending.append(node)
                node = node.left
            node = pending.pop()
            read.append(node.val)
            node = node.right
        return read

    for i in range(len(nodes)):
        for j in range(i + 1, len(nodes)):
            a, b = nodes[i], nodes[j]
            a.val, b.val = b.val, a.val
            values = read_in_order(root)
            falls = [k for k in range(1, len(values)) if values[k - 1] >= values[k]]
            if not falls:
                return
            a.val, b.val = b.val, a.val
