def max_average(root: TreeNode) -> float:
    best = float('-inf')
    tops = [root]
    while tops:
        top = tops.pop()
        # Add up the whole subtree under this top, from nothing.
        total = 0
        count = 0
        stack = [top]
        while stack:
            node = stack.pop()
            total += node.val
            count += 1
            if node.left is not None:
                stack.append(node.left)
            if node.right is not None:
                stack.append(node.right)
        average = total / count
        best = max(best, average)
        if top.right is not None:
            tops.append(top.right)
        if top.left is not None:
            tops.append(top.left)
    return best
