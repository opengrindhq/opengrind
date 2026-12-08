def build_tree(preorder: list[int], inorder: list[int]) -> TreeNode:
    # Wrong on purpose: the left side is pushed last, so the right side is built and consumed first.
    position = {value: i for i, value in enumerate(inorder)}
    root = None
    tasks = [(0, len(inorder), None, None)]
    next_index = 0
    while tasks:
        lo, hi, parent, side = tasks.pop()
        if lo >= hi:
            continue
        value = preorder[next_index]
        next_index += 1
        node = TreeNode(value, None, None)
        mid = position[value]
        if parent is None:
            root = node
        elif side == "left":
            parent.left = node
        else:
            parent.right = node
        tasks.append((lo, mid, node, "left"))
        tasks.append((mid + 1, hi, node, "right"))
    return root
