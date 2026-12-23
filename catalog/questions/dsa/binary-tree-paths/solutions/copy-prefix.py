def binary_tree_paths(root):
    answer = []
    if root is not None:
        walk(root, None, answer)
    return answer


def walk(node, so_far, paths):
    here = str(node.val) if so_far is None else so_far + "->" + str(node.val)
    if node.left is None and node.right is None:
        paths.append(here)
        return
    if node.left is not None:
        walk(node.left, here, paths)
    if node.right is not None:
        walk(node.right, here, paths)
