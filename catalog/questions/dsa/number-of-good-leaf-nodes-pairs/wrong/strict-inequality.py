def count_pairs(root, distance: int) -> int:
    good_pairs = 0

    def dfs(node):
        nonlocal good_pairs
        if not node:
            return []
        if not node.left and not node.right:
            return [1]

        left_dists = dfs(node.left)
        right_dists = dfs(node.right)

        for l in left_dists:
            for r in right_dists:
                # Mistake: strict inequality instead of <=
                if l + r < distance:
                    good_pairs += 1

        next_dists = []
        for d in left_dists + right_dists:
            if d + 1 < distance:
                next_dists.append(d + 1)
        return next_dists

    dfs(root)
    return good_pairs
