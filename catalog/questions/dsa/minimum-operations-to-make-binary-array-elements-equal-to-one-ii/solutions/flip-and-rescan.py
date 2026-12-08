def min_operations(nums: list[int]) -> int:
    # Rewrites the array for real each time a zero is met, then keeps scanning.
    values = list(nums)
    ops = 0
    for i in range(len(values)):
        if values[i] == 0:
            ops += 1
            for j in range(i, len(values)):
                values[j] ^= 1
    return ops
