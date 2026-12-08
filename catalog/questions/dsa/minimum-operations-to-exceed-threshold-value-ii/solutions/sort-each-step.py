def min_operations(nums: list[int], k: int) -> int:
    values = sorted(nums)
    ops = 0
    while values[0] < k:
        x, y = values[0], values[1]
        values = sorted(values[2:] + [2 * x + y])
        ops += 1
    return ops
