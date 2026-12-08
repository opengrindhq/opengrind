def lowest_common_ancestor(root, p, q):
    node, above = root, root
    while True:
        if p.val < node.val and q.val < node.val:
            above, node = node, node.left
        elif p.val > node.val and q.val > node.val:
            above, node = node, node.right
        else:
            return above
