def inorder_successor(val: list[int], left: list[int], right: list[int], parent: list[int], node: int) -> int:
    up = parent[node]
    while up != -1 and val[up] < val[node]:
        up = parent[up]
    return up
