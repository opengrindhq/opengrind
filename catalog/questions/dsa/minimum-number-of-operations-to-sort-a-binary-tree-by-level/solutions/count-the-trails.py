def minimum_operations(root: TreeNode) -> int:
    total = 0
    below = [root]
    while below:
        level = below
        below = [child for node in level for child in (node.left, node.right) if child is not None]
        values = [node.val for node in level]
        # An arrow (i, j) says that the value position i needs sits at position j.
        arrows = list(enumerate(sorted(range(len(values)), key=values.__getitem__)))
        seen = [False] * len(values)
        for start in range(len(values)):
            length = 0
            i = start
            while not seen[i]:
                seen[i] = True
                _, i = arrows[i]
                length += 1
            swaps = max(length - 1, 0)  # a loop already counted has length 0 here
            total += swaps
    return total
