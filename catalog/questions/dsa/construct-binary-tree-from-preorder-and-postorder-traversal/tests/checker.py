"""Several trees can fit the same two lists, so any tree is correct as long as its own traversals match.
The check rebuilds the answer from its level-order list and compares its preorder and postorder with the
given ones. Both traversals are done without recursion, so a 30-node chain never overflows the stack."""


def _from_level_order(levels):
    """Level-order list (None for a missing child) -> [value, left, right] nodes, or None if empty."""
    if not levels or levels[0] is None:
        return None
    root = [levels[0], None, None]
    queue, head, i = [root], 0, 1
    while head < len(queue) and i < len(levels):
        node = queue[head]
        head += 1
        for side in (1, 2):
            if i < len(levels) and levels[i] is not None:
                node[side] = [levels[i], None, None]
                queue.append(node[side])
            i += 1
    return root


def _preorder(root):
    out, stack = [], [root]
    while stack:
        node = stack.pop()
        out.append(node[0])
        for child in (node[2], node[1]):
            if child is not None:
                stack.append(child)
    return out


def _postorder(root):
    # Root, then right side, then left side, reversed: that is the postorder.
    out, stack = [], [root]
    while stack:
        node = stack.pop()
        out.append(node[0])
        for child in (node[1], node[2]):
            if child is not None:
                stack.append(child)
    return out[::-1]


def check(args, expected, actual):
    if not isinstance(actual, list) or not actual:
        return False
    if any(v is not None and (not isinstance(v, int) or isinstance(v, bool)) for v in actual):
        return False
    root = _from_level_order(actual)
    if root is None:
        return False
    return _preorder(root) == list(args["preorder"]) and _postorder(root) == list(args["postorder"])
