def find_mode(root: "TreeNode | None") -> list[int]:
    counts = {}
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        value = node.val
        counts[value] = count = counts.get(value, 0) + 1
        stack.append(node.left)
        stack.append(node.right)
    best = max(counts.values())
    return [v for v, c in counts.items() if c == best]
