def gather(node):
    if not node.children:
        leaves = [node.val]
        return leaves
    parts = [gather(child) for child in node.children]
    # Every value below this node is copied into a new list.
    leaves = [value for part in parts for value in part]
    return leaves


def sum_leaf_nodes(root):
    if root is None:
        return 0
    return sum(gather(root))
