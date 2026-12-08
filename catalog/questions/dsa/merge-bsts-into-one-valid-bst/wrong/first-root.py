def can_merge(trees):
    # Wrong on purpose: treats the first tree as the final root, whatever the hanging says.
    root_of = {t.val: i for i, t in enumerate(trees)}
    attachments = []
    for t in trees:
        stack = [t]
        while stack:
            node = stack.pop()
            if node.left is None and node.right is None and node is not t and node.val in root_of:
                attachments.append((node, root_of[node.val]))
            stack.extend(c for c in (node.left, node.right) if c is not None)
    for leaf, j in attachments:
        leaf.left = trees[j].left
        leaf.right = trees[j].right
    root = trees[0]
    prev, stack, node = None, [], root
    while stack or node is not None:
        while node is not None:
            stack.append(node)
            node = node.left
        node = stack.pop()
        if prev is not None and node.val <= prev:
            return None
        prev = node.val
        node = node.right
    return root
