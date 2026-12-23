def binary_tree_paths(root):
    answer = []
    if root is not None:
        walk(root, [], answer)
    return answer


def walk(node, values, paths):
    values.append(str(node.val))
    if node.left is None and node.right is None:
        paths.append("->".join(values))  # a new string, since the list itself keeps changing
    else:
        if node.left is not None:
            walk(node.left, values, paths)
        if node.right is not None:
            walk(node.right, values, paths)
    removed = values.pop()  # everything below is finished, so the list is as it was before this node
