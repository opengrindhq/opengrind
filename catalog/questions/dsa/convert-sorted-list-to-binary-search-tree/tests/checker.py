"""Many balanced search trees hold the same sorted values, so this checks the shape of the answer rather than
matching one tree. The tree, given in level order with null for gaps, must hold the list's values in order
(in-order), and at every node the two subtrees must differ in height by at most one."""


def check(args, expected, actual):
    values = list(args["head"])
    if actual is None or actual == []:
        return values == []
    if not isinstance(actual, list) or actual[0] is None:
        return False

    # Rebuild the tree from level order: each node takes the next two entries for its children.
    root = {"val": actual[0], "left": None, "right": None}
    queue = [root]
    pos = 1
    q = 0
    while q < len(queue):
        node = queue[q]
        q += 1
        for side in ("left", "right"):
            if pos >= len(actual):
                break
            value = actual[pos]
            pos += 1
            if value is not None:
                child = {"val": value, "left": None, "right": None}
                node[side] = child
                queue.append(child)
    if any(v is not None for v in actual[pos:]):
        return False

    # Heights, children before parents, without recursion so a lopsided tree cannot overflow the stack.
    order = []
    stack = [root]
    while stack:
        node = stack.pop()
        order.append(node)
        for side in ("left", "right"):
            if node[side] is not None:
                stack.append(node[side])
    height = {}
    for node in reversed(order):
        lh = height[id(node["left"])] if node["left"] is not None else 0
        rh = height[id(node["right"])] if node["right"] is not None else 0
        if abs(lh - rh) > 1:
            return False
        height[id(node)] = 1 + max(lh, rh)

    # In-order values must be exactly the list's values, in the list's order.
    inorder = []
    stack = []
    node = root
    while stack or node is not None:
        while node is not None:
            stack.append(node)
            node = node["left"]
        node = stack.pop()
        inorder.append(node["val"])
        node = node["right"]
    return inorder == values
