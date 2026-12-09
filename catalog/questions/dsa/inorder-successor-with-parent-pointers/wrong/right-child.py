def inorder_successor(val: list[int], left: list[int], right: list[int], parent: list[int], node: int) -> int:
    if right[node] != -1:
        return right[node]
    child, up = node, parent[node]
    while up != -1 and right[up] == child:
        child, up = up, parent[up]
    return up
