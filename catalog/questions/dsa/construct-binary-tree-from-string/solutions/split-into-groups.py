def tree_from_string(s: str):
    # Builds the subtree that text describes.
    def build(text):
        if text == "":
            return None
        value_end = len(text)
        groups = []  # The text inside each outer pair, left side first.
        depth = 0
        start = 0
        for k, c in enumerate(text):
            if c == "(":
                if depth == 0:
                    if not groups:
                        value_end = k
                    start = k + 1
                depth += 1
            elif c == ")":
                depth -= 1
                # Back to depth 0: this parenthesis matches the one that opened the group.
                if depth == 0:
                    groups.append(text[start:k])
        node = TreeNode(int(text[:value_end]), None, None)
        for g in range(len(groups)):
            side = "left" if g == 0 else "right"
            child = build(groups[g])
            if side == "left":
                node.left = child
            else:
                node.right = child
        return node

    return build(s)
