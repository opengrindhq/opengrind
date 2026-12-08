def is_sub_path(head, root):
    # Wrong on purpose: at each step it takes the left child when that child has the next value,
    # and never tries the right child then.
    def follow(node, cur):
        while True:
            if node is None or node.val != cur.val:
                return False
            if cur.next is None:
                return True
            cur = cur.next
            if node.left is not None and node.left.val == cur.val:
                node = node.left
            else:
                node = node.right

    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        if follow(node, head):
            return True
        stack.append(node.left)
        stack.append(node.right)
    return False
