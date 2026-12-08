def build_tree(preorder: list[int], inorder: list[int]) -> TreeNode:
    root = TreeNode(preorder[0], None, None)
    work = [(root, preorder, inorder)]
    while work:
        node, pre, ino = work.pop()
        k = ino.index(pre[0])
        left_pre, left_ino = pre[1:k + 1], ino[:k]
        right_pre, right_ino = pre[k + 1:], ino[k + 1:]
        if left_pre:
            node.left = TreeNode(left_pre[0], None, None)
            work.append((node.left, left_pre, left_ino))
        if right_pre:
            node.right = TreeNode(right_pre[0], None, None)
            work.append((node.right, right_pre, right_ino))
    return root
