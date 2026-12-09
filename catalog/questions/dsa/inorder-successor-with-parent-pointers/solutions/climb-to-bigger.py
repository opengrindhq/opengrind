def inorder_successor(val: list[int], left: list[int], right: list[int], parent: list[int], node: int) -> int:
    if right[node] != -1:
        cur = right[node]
        while left[cur] != -1:
            cur = left[cur]
        return cur
    up = parent[node]
    while up != -1 and val[up] < val[node]:
        up = parent[up]
    return up
