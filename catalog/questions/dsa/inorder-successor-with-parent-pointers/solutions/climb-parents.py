def inorder_successor(val: list[int], left: list[int], right: list[int], parent: list[int], node: int) -> int:
    if right[node] != -1:
        cur = right[node]
        while left[cur] != -1:
            cur = left[cur]
        return cur
    # Climb while we come up from a right child; the first parent reached from its left child is next.
    child, up = node, parent[node]
    while up != -1 and right[up] == child:
        child, up = up, parent[up]
    return up
