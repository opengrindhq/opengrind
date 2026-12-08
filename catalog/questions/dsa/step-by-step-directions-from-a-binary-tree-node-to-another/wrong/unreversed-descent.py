from collections import deque


def get_directions(root, start_value: int, dest_value: int) -> str:
    # Wrong on purpose: the destination's moves are written bottom first and never reversed.
    parent = {}
    queue = deque([root])
    while queue:
        node = queue.popleft()
        if node.left is not None:
            parent[node.left.val] = (node.val, "L")
            queue.append(node.left)
        if node.right is not None:
            parent[node.right.val] = (node.val, "R")
            queue.append(node.right)
    above_start = {start_value}
    value = start_value
    while value in parent:
        value = parent[value][0]
        above_start.add(value)
    lca = dest_value
    down = []
    while lca not in above_start:
        lca, side = parent[lca]
        down.append(side)
    ups = 0
    value = start_value
    while value != lca:
        value = parent[value][0]
        ups += 1
    return "U" * ups + "".join(down)
