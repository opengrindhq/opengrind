def min_array_sum(nums: list[int], k: int, op1: int, op2: int) -> int:
    # Wrong on purpose: halve the largest values first, then subtract k from the largest values that are still at least k.
    values = sorted(nums, reverse=True)
    for i in range(min(op1, len(values))):
        values[i] = (values[i] + 1) // 2
    values.sort(reverse=True)
    left = op2
    for i in range(len(values)):
        if left and values[i] >= k:
            values[i] -= k
            left -= 1
    return sum(values)
