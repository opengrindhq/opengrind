def build_tree(preorder: list[int], inorder: list[int]) -> TreeNode:
    position = {value: i for i, value in enumerate(inorder)}
    root = None
    # A pending side is an inorder range [lo, hi) and the node it hangs from.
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
        # The right side is pushed first, so the left side is popped and consumed first.
        tasks.append((mid + 1, hi, node, "right"))
        tasks.append((lo, mid, node, "left"))
    return root
