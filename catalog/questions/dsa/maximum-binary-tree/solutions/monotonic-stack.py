def construct_maximum_binary_tree(nums):
    stack = []
    for v in nums:
        node = TreeNode(v, None, None)
        last = None
        while stack and stack[-1].val < v:
            last = stack.pop()
        node.left = last
        if stack:
            stack[-1].right = node
        stack.append(node)
    return stack[0]
