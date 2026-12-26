def min_operations(nums: list[int], k: int) -> int:
    values = sorted(nums)
    ops = 0
    while values[0] < k:
        x, y = values[0], values[1]
        merged = 2 * x + y
        changed = values[2:] + [merged]
        values = sorted(changed)
        ops += 1
    return ops
