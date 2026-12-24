def leaf_similar(root1, root2):
    def leaf_values(root):
        # Explicit stack, with the right child pushed first so the left leaves come out first.
        leaves = []
        stack = [root] if root is not None else []
        while stack:
            node = stack.pop()
            if node.left is None and node.right is None:
                leaves.append(node.val)
                continue
            if node.right is not None:
                stack.append(node.right)
            if node.left is not None:
                stack.append(node.left)
        return leaves

    leaves1 = leaf_values(root1)
    leaves2 = leaf_values(root2)
    return leaves1 == leaves2
