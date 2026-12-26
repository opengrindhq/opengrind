def count_triplets(root, x: int) -> int:
    # Wrong on purpose: compares each parent and child pair and never looks at the grandparent.
    if root is None:
        return 0
    count = 0
    stack = [root]
    while stack:
        node = stack.pop()
        for child in (node.left, node.right):
            if child is not None:
                pair = node.val + child.val
                if pair > x:
                    count += 1
                stack.append(child)
    return count
