def clone_tree(root):
    # Wrong on purpose: one copy per value, reused wherever that value appears again.
    if root is None:
        return None
    copies = {}

    def copy_of(node):
        if node.val in copies:
            return copies[node.val]
        clone = copies[node.val] = Node(node.val, [])
        clone.children = [copy_of(child) for child in node.children]
        return clone

    return copy_of(root)
