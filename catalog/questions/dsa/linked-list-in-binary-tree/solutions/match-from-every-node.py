def is_sub_path(head, root):
    # cur is the list node that must sit on this tree node.
    def matches(cur, node):
        if cur is None:
            return True
        if node is None or node.val != cur.val:
            return False
        return matches(cur.next, node.left) or matches(cur.next, node.right)

    # The starts wait on an explicit stack, so a deep tree can't overflow the call stack.
    stack = [root]
    while stack:
        start = stack.pop()
        if start is None:
            continue
        if matches(head, start):
            return True
        stack.append(start.left)
        stack.append(start.right)
    return False
