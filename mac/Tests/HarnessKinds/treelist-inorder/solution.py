def to_list(root):
    head = last = None
    stack, node = [], root
    while stack or node:
        while node:
            stack.append(node)
            node = node.left
        node = stack.pop()
        after = node.right
        if last:
            last.right = node
        else:
            head = node
        node.left = last
        last, node = node, after
    return head
