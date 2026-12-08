def min_swaps(arr: list[int]) -> int:
    n = len(arr)
    order = []
    stack = []
    cur = 0
    while cur < n or stack:
        while cur < n:
            stack.append(cur)
            cur = 2 * cur + 1
        cur = stack.pop()
        order.append(cur)
        cur = 2 * cur + 2
    rank = {v: k for k, v in enumerate(sorted(arr))}
    perm = [order[rank[arr[i]]] for i in range(n)]
    seen = [False] * n
    cycles = 0
    for i in range(n):
        if not seen[i]:
            cycles += 1
            j = i
            while not seen[j]:
                seen[j] = True
                j = perm[j]
    return n - cycles
