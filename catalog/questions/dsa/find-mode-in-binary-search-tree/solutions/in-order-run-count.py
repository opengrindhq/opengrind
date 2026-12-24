def find_mode(root: "TreeNode | None") -> list[int]:
    modes = []
    best = 0
    count = 0
    prev = None
    started = False
    pending = []
    node = root
    while pending or node is not None:
        while node is not None:
            pending.append(node)
            node = node.left
        current = pending.pop()
        value = current.val
        # Read in order, equal values sit next to each other, so a run ends when the value changes.
        if started and value == prev:
            count += 1
        else:
            prev = value
            count = 1
            started = True
        if count > best:
            best = count
            modes = [value]
        elif count == best:
            modes.append(value)
        node = current.right
    return modes
