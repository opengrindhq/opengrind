def inorder_successor(root, target):
    pending = []
    node = root
    found = False
    while pending or node:
        while node:
            pending.append(node)
            node = node.left
        visited = pending.pop()
        if found:
            return visited.val
        if visited.val == target:
            found = True
        node = visited.right
    return -1
