def inorder_successor(val: list[int], left: list[int], right: list[int], parent: list[int], node: int) -> int:
    root = node
    while parent[root] != -1:
        root = parent[root]
    stack, cur, seen = [], root, False
    while stack or cur != -1:
        # Go as far left as possible, keeping the nodes passed on the way for later.
        while cur != -1:
            stack.append(cur)
            cur = left[cur]
        visited = stack.pop()
        if seen:
            return visited  # the first node visited after the given one
        seen = visited == node
        cur = right[visited]
    return -1
