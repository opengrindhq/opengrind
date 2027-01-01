def max_num_of_marked_indices(nums: list[int]) -> int:
    values = sorted(nums)
    n = len(values)
    best = 0
    for pairs in range(1, n // 2 + 1):
        smalls = values[:pairs]
        start = n - pairs
        partners = values[start:]
        fitting = 0
        while fitting < pairs and 2 * smalls[fitting] <= partners[fitting]:
            fitting += 1
        if fitting < pairs:
            break
        best = pairs
    return 2 * best
