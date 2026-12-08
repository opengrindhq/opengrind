def construct_maximum_binary_tree(nums):
    stack = []
    for v in nums:
        node = TreeNode(v, None, None)
        left = None
        while stack and stack[-1].val < v:
            popped = stack.pop()
            if left is None:
                left = popped
        node.left = left
        if stack:
            stack[-1].right = node
        stack.append(node)
    return stack[0]
