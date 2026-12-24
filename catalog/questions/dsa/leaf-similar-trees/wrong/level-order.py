def leaf_similar(root1, root2):
    # Wrong on purpose: walks level by level, so a shallow leaf on the right comes before a deeper one on the left.
    def leaf_values(root):
        leaves = []
        queue = [root] if root is not None else []
        while queue:
            node = queue.pop(0)
            if node.left is None and node.right is None:
                leaves.append(node.val)
                continue
            if node.left is not None:
                queue.append(node.left)
            if node.right is not None:
                queue.append(node.right)
        return leaves

    leaves1 = leaf_values(root1)
    leaves2 = leaf_values(root2)
    return leaves1 == leaves2
