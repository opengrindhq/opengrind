def smallest_from_leaf(root) -> str:
    best = None
    # letters[d] is the letter of the node at depth d on the path being walked.
    letters = []
    stack = [(root, 0)]
    while stack:
        node, depth = stack.pop()
        letter = chr(ord("a") + node.val)
        if depth == len(letters):
            letters.append(letter)
        else:
            letters[depth] = letter
        if node.left is None and node.right is None:
            word = "".join(letters[d] for d in range(depth, -1, -1))
            if best is None or word < best:
                best = word
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, depth + 1))
    return best
