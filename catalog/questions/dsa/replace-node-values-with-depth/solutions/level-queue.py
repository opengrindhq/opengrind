from collections import deque


def replace_with_depth(nodes: list[int]) -> list[int]:
    out = list(nodes)
    # Queue items are (position of a real node, its depth). Real nodes are queued in list order.
    queue = deque([(0, 0)])
    next_slot = 1
    while queue:
        pos, depth = queue.popleft()
        out[pos] = depth
        for _ in range(2):
            if next_slot < len(nodes) and nodes[next_slot] != -1:
                queue.append((next_slot, depth + 1))
            next_slot += 1
    return out
