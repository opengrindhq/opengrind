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
    return [max(counts, key=counts.get)]
