def get_all_elements(root1, root2):
    # Wrong on purpose: a set keeps one copy of each value, so a value held by both trees is lost once.
    return sorted(set(_in_order(root1)) | set(_in_order(root2)))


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
