def two_sum_bsts(root1, root2, target):
    # Wrong on purpose: one set holds values from both trees, so two values from the same tree can pair.
    seen = set()
    for root in (root1, root2):
        stack = [root]
        while stack:
            node = stack.pop()
            if node is None:
                continue
            if target - node.val in seen:
                return True
            seen.add(node.val)
            stack.append(node.left)
            stack.append(node.right)
    return False
