def find_mode(root: "TreeNode | None") -> list[int]:
    modes = []
    best = 0
    count = 0
    prev = None
    pending = []
    node = root
    while pending or node is not None:
        while node is not None:
            pending.append(node)
            node = node.left
        node = pending.pop()
        value = node.val
        if value == prev:
            count += 1
        else:
            prev = value
        if count > best:
            best = count
            modes = [value]
        elif count == best:
            modes.append(value)
        node = node.right
    return modes
