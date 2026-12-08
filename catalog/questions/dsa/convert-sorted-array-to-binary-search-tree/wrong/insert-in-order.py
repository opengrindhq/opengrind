def sorted_array_to_bst(nums):
    # Wrong on purpose: inserts each value into a search tree in the given order, so sorted input makes a chain.
    root = None
    for v in nums:
        if root is None:
            root = TreeNode(v, None, None)
            continue
        node = root
        while True:
            if v < node.val:
                if node.left is None:
                    node.left = TreeNode(v, None, None)
                    break
                node = node.left
            else:
                if node.right is None:
                    node.right = TreeNode(v, None, None)
                    break
                node = node.right
    return root
