def smallest_from_leaf(root) -> str:
    # Wrong on purpose: each node keeps only the smaller word from below, too early to know which one wins.
    return spell(root)


def spell(node):
    letter = chr(ord("a") + node.val)
    if node.left is None and node.right is None:
        word = letter
    elif node.right is None:
        word = spell(node.left) + letter
    elif node.left is None:
        word = spell(node.right) + letter
    else:
        word = min(spell(node.left), spell(node.right)) + letter
    return word
