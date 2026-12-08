def minimum_operations(root: TreeNode) -> int:
    def swaps_for_level(values: list[int]) -> int:
        # rank[j] is the position holding the value that belongs at position j.
        rank = sorted(range(len(values)), key=values.__getitem__)
        seen = [False] * len(values)
        swaps = 0
        for start in range(len(values)):
            length = 0
            i = start
            while not seen[i]:
                seen[i] = True
                i = rank[i]
                length += 1
            swaps += max(length - 1, 0)
        return swaps

    total = 0
    level = [root]
    while level:
        total += swaps_for_level([node.val for node in level])
        level = [child for node in level for child in (node.left, node.right) if child is not None]
    return total
