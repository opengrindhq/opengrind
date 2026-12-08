def kth_smallest(root, k: int) -> int:
    pending = []
    node = root
    seen = 0
    while pending or node is not None:
        while node is not None:
            pending.append(node)
            node = node.left
        node = pending.pop()
        seen += 1
        if seen == k:
            return node.val
        node = node.right
    return -1
