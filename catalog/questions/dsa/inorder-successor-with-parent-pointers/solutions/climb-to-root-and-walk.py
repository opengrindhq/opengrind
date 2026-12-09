def inorder_successor(val: list[int], left: list[int], right: list[int], parent: list[int], node: int) -> int:
    root = node
    while parent[root] != -1:
        root = parent[root]
    stack, cur, seen = [], root, False
    while stack or cur != -1:
        while cur != -1:
            stack.append(cur)
            cur = left[cur]
        cur = stack.pop()
        if seen:
            return cur
        seen = cur == node
        cur = right[cur]
    return -1
