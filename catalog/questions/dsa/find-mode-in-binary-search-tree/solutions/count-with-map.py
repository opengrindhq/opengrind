def find_mode(root: "TreeNode | None") -> list[int]:
    counts = {}
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        counts[node.val] = counts.get(node.val, 0) + 1
        stack.append(node.left)
        stack.append(node.right)
    best = max(counts.values())
    return [v for v, c in counts.items() if c == best]
