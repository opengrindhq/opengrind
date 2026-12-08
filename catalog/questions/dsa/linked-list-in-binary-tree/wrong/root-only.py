def is_sub_path(head, root):
    # Wrong on purpose: the list is only matched from the root.
    def match(node, cur):
        if cur is None:
            return True
        if node is None or node.val != cur.val:
            return False
        return match(node.left, cur.next) or match(node.right, cur.next)

    return match(root, head)
