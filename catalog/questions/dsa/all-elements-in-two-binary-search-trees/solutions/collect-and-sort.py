def get_all_elements(root1, root2):
    values = []
    for root in (root1, root2):
        stack = [root] if root else []
        while stack:
            node = stack.pop()
            values.append(node.val)
            if node.left:
                stack.append(node.left)
            if node.right:
                stack.append(node.right)
    return sorted(values)
