def tree_to_string(root: TreeNode) -> str:
    pieces = []
    # Each item is text to write as it is, or a node whose text is still to come.
    todo = [root]
    while todo:
        item = todo.pop()
        if isinstance(item, str):
            pieces.append(item)
            continue
        pieces.append(str(item.val))
        parts = []
        if item.left is not None:
            parts += ["(", item.left, ")"]
        elif item.right is not None:
            parts.append("()")
        if item.right is not None:
            parts += ["(", item.right, ")"]
        todo.extend(reversed(parts))
    return "".join(pieces)
