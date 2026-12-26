def inorder_successor(val: list[int], left: list[int], right: list[int], parent: list[int], node: int) -> int:
    if right[node] != -1:
        # Right once, then left to the end: each node reached is smaller than the last.
        cur = right[node]
        while cur != -1:
            best = cur
            cur = left[cur]
        return best
    # Nothing below on the right: climb to the first bigger value.
    up = parent[node]
    while up != -1 and val[up] < val[node]:
        up = parent[up]
    return up
