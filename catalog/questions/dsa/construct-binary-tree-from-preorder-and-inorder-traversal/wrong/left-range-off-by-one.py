def build_tree(preorder: list[int], inorder: list[int]) -> TreeNode:
    # Wrong on purpose: the left side stops one value short, so the value just before the root is dropped.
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
        tasks.append((mid + 1, hi, node, "right"))
        tasks.append((lo, mid - 1, node, "left"))
    return root
