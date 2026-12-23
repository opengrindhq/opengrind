def binary_tree_paths(root):
    # Wrong on purpose: the value is never removed on the way back up.
    answer = []
    if root is not None:
        walk(root, [], answer)
    return answer


def walk(node, values, paths):
    values.append(str(node.val))
    if node.left is None and node.right is None:
        paths.append("->".join(values))
    if node.left is not None:
        walk(node.left, values, paths)
    if node.right is not None:
        walk(node.right, values, paths)
