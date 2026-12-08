def min_swaps(arr: list[int]) -> int:
    # Wrong on purpose: sorts the array itself, ignoring the tree shape.
    n = len(arr)
    rank = {v: k for k, v in enumerate(sorted(arr))}
    perm = [rank[v] for v in arr]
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
