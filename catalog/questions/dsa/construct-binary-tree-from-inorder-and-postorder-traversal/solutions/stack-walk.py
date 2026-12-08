def build_tree(inorder: list[int], postorder: list[int]):
    if not postorder:
        return None
    root = TreeNode(postorder[-1])
    stack = [root]
    i = len(inorder) - 1
    for k in range(len(postorder) - 2, -1, -1):
        node = TreeNode(postorder[k])
        parent = None
        while stack and stack[-1].val == inorder[i]:
            parent = stack.pop()
            i -= 1
        if parent is not None:
            parent.left = node
        else:
            stack[-1].right = node
        stack.append(node)
    return root
