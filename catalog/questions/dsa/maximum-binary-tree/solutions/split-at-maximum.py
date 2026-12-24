def construct_maximum_binary_tree(nums):
    # Each job is a slice of nums, plus the node and side it hangs from. An explicit list of jobs
    # keeps a 1000-deep tree from overflowing the call stack.
    root = None
    jobs = [(0, len(nums), None, "")]
    while jobs:
        lo, hi, parent, side = jobs.pop()
        size = hi - lo
        if size == 0:
            continue
        top = lo
        for i in range(lo + 1, hi):
            if nums[i] > nums[top]:
                top = i
        node = TreeNode(nums[top], None, None)
        if parent is None:
            root = node
        elif side == "left":
            parent.left = node
        else:
            parent.right = node
        jobs.append((lo, top, node, "left"))
        jobs.append((top + 1, hi, node, "right"))
    return root
