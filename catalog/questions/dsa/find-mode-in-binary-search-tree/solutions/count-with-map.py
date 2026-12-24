def find_mode(root: "TreeNode | None") -> list[int]:
    counts = {}
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        value = node.val
        count = counts.get(value, 0) + 1
        counts[value] = count
        stack.append(node.left)
        stack.append(node.right)
    best = max(counts.values())
    return [value for value, count in counts.items() if count == best]
