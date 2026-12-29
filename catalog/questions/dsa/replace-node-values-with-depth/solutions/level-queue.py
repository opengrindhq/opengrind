from collections import deque


def replace_with_depth(nodes: list[int]) -> list[int]:
    out = list(nodes)
    # Queue items are (slot of a real node, its depth). Real nodes are queued in list order.
    queue = deque([(0, 0)])
    next_slot = 1
    while queue:
        pos, depth = queue.popleft()
        out[pos] = depth
        # The next two unused slots belong to this node.
        left, right = next_slot, next_slot + 1
        next_slot += 2
        child_depth = depth + 1
        for slot in (left, right):
            if slot < len(nodes) and nodes[slot] != -1:
                queue.append((slot, child_depth))
    return out
