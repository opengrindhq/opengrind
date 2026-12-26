def can_merge(trees):
    root_of = {}
    for i, t in enumerate(trees):
        root_of[t.val] = i

    attached = {}
    attachments = []  # (leaf, index of the tree that hangs there)
    total = 0
    for t in trees:
        stack = [t]
        while stack:
            node = stack.pop()
            total += 1
            if node.left is None and node.right is None and node is not t and node.val in root_of:
                match = root_of[node.val]
                attachments.append((node, match))
                attached[node.val] = attached.get(node.val, 0) + 1
            for child in (node.left, node.right):
                if child is not None:
                    stack.append(child)

    if any(count > 1 for count in attached.values()):
        return None
    finals = [i for i, t in enumerate(trees) if t.val not in attached]
    if len(finals) != 1:
        return None

    for leaf, j in attachments:
        leaf.left = trees[j].left
        leaf.right = trees[j].right

    root = trees[finals[0]]
    seen, prev = 0, None
    stack, node = [], root
    while stack or node is not None:
        while node is not None:
            stack.append(node)
            node = node.left
        node = stack.pop()
        if prev is not None and node.val <= prev:
            return None
        prev = node.val
        seen += 1
        node = node.right
    return root if seen == total - (len(trees) - 1) else None
