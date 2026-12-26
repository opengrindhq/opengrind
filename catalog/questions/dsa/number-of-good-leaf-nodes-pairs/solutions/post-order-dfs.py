def count_pairs(root, distance: int) -> int:
    good_pairs = 0

    def dfs(node):
        nonlocal good_pairs
        if not node:
            return []
        if not node.left and not node.right:
            up = [1]
            return up

        left_dists = dfs(node.left)
        right_dists = dfs(node.right)

        for l in left_dists:
            for r in right_dists:
                # length: the links on the path that joins these two leaves.
                length = l + r
                if length <= distance:
                    good_pairs += 1

        # up: how far the leaves below are from the parent, without those too far to pair again.
        up = [d + 1 for d in left_dists + right_dists if d + 1 < distance]
        return up

    dfs(root)
    return good_pairs
