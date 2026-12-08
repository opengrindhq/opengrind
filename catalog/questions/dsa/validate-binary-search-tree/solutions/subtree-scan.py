def is_valid_bst(root):
    def under(node):
        # Every value in the subtree below this node, found without recursion.
        out = []
        stack = [node]
        while stack:
            cur = stack.pop()
            out.append(cur.val)
            if cur.left is not None:
                stack.append(cur.left)
            if cur.right is not None:
                stack.append(cur.right)
        return out

    nodes = [root]
    while nodes:
        node = nodes.pop()
        if node is None:
            continue
        if node.left is not None and max(under(node.left)) >= node.val:
            return False
        if node.right is not None and min(under(node.right)) <= node.val:
            return False
        nodes.append(node.left)
        nodes.append(node.right)
    return True
