def insert_into_max_tree(root, val):
    nums = []

    def read(cur):
        # Left side, then the node, then right side: the order the values had in the list.
        if cur is None:
            return
        read(cur.left)
        nums.append(cur.val)
        read(cur.right)

    def build(lo, hi):
        # Build the tree of the piece nums[lo], ..., nums[hi - 1].
        size = hi - lo
        if size == 0:
            return None
        top = lo
        for i in range(lo + 1, hi):
            if nums[i] > nums[top]:
                top = i
        largest = nums[top]
        node = TreeNode(largest, None, None)
        node.left = build(lo, top)
        node.right = build(top + 1, hi)
        return node

    read(root)
    nums.append(val)
    return build(0, len(nums))
