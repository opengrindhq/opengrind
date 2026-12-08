def is_sub_path(head, root):
    def match(node, cur):
        if cur is None:
            return True
        if node is None or node.val != cur.val:
            return False
        return match(node.left, cur.next) or match(node.right, cur.next)

    # Explicit stack instead of recursion, so a deep tree can't overflow the call stack.
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        if match(node, head):
            return True
        stack.append(node.left)
        stack.append(node.right)
    return False
