def increasing_b_s_t(root):
    dummy = TreeNode(0, None, None)
    tail = dummy
    stack = []
    node = root
    while stack or node:
        while node:
            stack.append(node)
            node = node.left
        node = stack.pop()
        # Its left subtree is already on the way out, so the pointer can go.
        node.left = None
        tail.right = node
        tail = node
        node = node.right
    return dummy.right
