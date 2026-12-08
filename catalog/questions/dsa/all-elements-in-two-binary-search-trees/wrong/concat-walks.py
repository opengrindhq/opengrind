def get_all_elements(root1, root2):
    # Wrong on purpose: joins the two in-order walks end to end, without merging them.
    return _in_order(root1) + _in_order(root2)


def _in_order(root):
    out, stack, node = [], [], root
    while stack or node:
        while node:
            stack.append(node)
            node = node.left
        node = stack.pop()
        out.append(node.val)
        node = node.right
    return out
