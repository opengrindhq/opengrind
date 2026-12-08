from collections import deque


def get_directions(root, start_value: int, dest_value: int) -> str:
    # Wrong on purpose: climbs all the way to the root, even when the two nodes meet lower down.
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
    ups = 0
    value = start_value
    while value in parent:
        value = parent[value][0]
        ups += 1
    down = []
    value = dest_value
    while value in parent:
        value, side = parent[value]
        down.append(side)
    return "U" * ups + "".join(reversed(down))
