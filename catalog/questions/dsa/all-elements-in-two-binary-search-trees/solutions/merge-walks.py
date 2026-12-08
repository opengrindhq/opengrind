def get_all_elements(root1, root2):
    first = _in_order(root1)
    second = _in_order(root2)
    out, i, j = [], 0, 0
    while i < len(first) and j < len(second):
        if first[i] <= second[j]:
            out.append(first[i])
            i += 1
        else:
            out.append(second[j])
            j += 1
    out.extend(first[i:])
    out.extend(second[j:])
    return out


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
