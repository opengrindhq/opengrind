def connect(root):
    level = [root] if root else []
    while level:
        for a, b in zip(level, level[1:]):
            a.next = b
        level = [c for n in level for c in (n.left, n.right) if c]
    return root
