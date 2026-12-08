def minimum_operations(nums: list[int], target: list[int]) -> int:
    # Wrong on purpose: adds up the rises from one needed move to the next but leaves out the closing step
    # from the last entry back to zero.
    total = 0
    prev = 0
    for a, b in zip(nums, target):
        d = b - a
        total += max(0, d - prev)
        prev = d
    return total
