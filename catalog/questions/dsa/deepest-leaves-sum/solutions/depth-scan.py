def deepest_leaves_sum(root):
    answer, depth = 0, 0
    while True:
        total, found = 0, False
        stack = [(root, 0)]
        while stack:
            node, d = stack.pop()
            if d == depth:
                total += node.val
                found = True
            else:
                for child in (node.left, node.right):
                    if child is not None:
                        stack.append((child, d + 1))
        if not found:
            return answer
        answer = total
        depth += 1
