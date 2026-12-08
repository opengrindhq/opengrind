def can_merge(trees):
    # Wrong on purpose: checks each node only against its own parent.
    root_of = {t.val: i for i, t in enumerate(trees)}
    attached, attachments, total = {}, [], 0
    for t in trees:
        stack = [t]
        while stack:
            node = stack.pop()
            total += 1
            if node.left is None and node.right is None and node is not t and node.val in root_of:
                attachments.append((node, root_of[node.val]))
                attached[node.val] = attached.get(node.val, 0) + 1
            stack.extend(c for c in (node.left, node.right) if c is not None)
    if any(count > 1 for count in attached.values()):
        return None
    finals = [i for i, t in enumerate(trees) if t.val not in attached]
    if len(finals) != 1:
        return None
    for leaf, j in attachments:
        leaf.left = trees[j].left
        leaf.right = trees[j].right
    root = trees[finals[0]]
    ok, reached, stack = True, 0, [root]
    while stack:
        node = stack.pop()
        reached += 1
        if node.left is not None and node.left.val >= node.val:
            ok = False
        if node.right is not None and node.right.val <= node.val:
            ok = False
        stack.extend(c for c in (node.left, node.right) if c is not None)
    return root if ok and reached == total - (len(trees) - 1) else None
