def get_directions(root, start_value: int, dest_value: int) -> str:
    def find_parent(child):
        # Search the whole tree for the node whose child is `child`.
        stack = [root]
        while stack:
            node = stack.pop()
            if node.left is not None and node.left.val == child:
                return node.val, "L"
            if node.right is not None and node.right.val == child:
                return node.val, "R"
            if node.left is not None:
                stack.append(node.left)
            if node.right is not None:
                stack.append(node.right)
        raise ValueError("value not in tree")

    def path_from_root(value):
        letters = []
        while value != root.val:
            value, side = find_parent(value)
            letters.append(side)
        return letters[::-1]

    up = path_from_root(start_value)
    down = path_from_root(dest_value)
    # The moves both paths begin with: down to the last node they share.
    common = 0
    while common < min(len(up), len(down)) and up[common] == down[common]:
        common += 1
    walk = "U" * (len(up) - common) + "".join(down[common:])
    return walk
