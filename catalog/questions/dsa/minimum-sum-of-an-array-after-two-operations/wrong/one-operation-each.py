def min_array_sum(nums: list[int], k: int, op1: int, op2: int) -> int:
    # Wrong on purpose: each position gets at most one operation, whichever saves the most.
    total = sum(nums)
    halves_left, subtracts_left = op1, op2
    used = [False] * len(nums)
    while True:
        options = []
        for i, x in enumerate(nums):
            if used[i]:
                continue
            if halves_left and x - (x + 1) // 2 > 0:
                options.append((x - (x + 1) // 2, i, 1))
            if subtracts_left and x >= k and k > 0:
                options.append((k, i, 2))
        if not options:
            break
        saving, i, kind = max(options)
        total -= saving
        used[i] = True
        if kind == 1:
            halves_left -= 1
        else:
            subtracts_left -= 1
    return total
