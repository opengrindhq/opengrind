def inorder_successor(root, target):
    stack = []
    node = root
    found = False
    while stack or node:
        while node:
            stack.append(node)
            node = node.left
        node = stack.pop()
        if found:
            return node.val
        if node.val == target:
            found = True
        node = node.right
    return -1
