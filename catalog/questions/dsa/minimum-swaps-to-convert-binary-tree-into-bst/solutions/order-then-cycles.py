def min_swaps(arr: list[int]) -> int:
    n = len(arr)
    # Read the slots left side, node, right side: a search tree's values rise in this order.
    order = []
    stack = []
    cur = 0
    while cur < n or stack:
        while cur < n:
            stack.append(cur)
            cur = 2 * cur + 1
        node = stack.pop()
        order.append(node)
        cur = 2 * node + 2
    values = sorted(arr)
    rank = {v: k for k, v in enumerate(values)}
    # perm[i] is the slot where the value now in slot i belongs.
    perm = []
    for i in range(n):
        place = rank[arr[i]]
        target = order[place]
        perm.append(target)
    seen = [False] * n
    cycles = 0
    for start in range(n):
        if not seen[start]:
            cycles += 1
            nxt = start
            while not seen[nxt]:
                slot = nxt
                seen[slot] = True
                nxt = perm[slot]
    # A loop of k slots takes k - 1 swaps, so each loop saves one.
    return n - cycles
