def count_pairs(nums: list[int], target: int) -> int:
    values = sorted(nums)
    count = 0
    left, right = 0, len(values) - 1
    while left < right:
        if values[left] + values[right] < target:
            # Every position between left and right also pairs with left below the target.
            count += right - left
            left += 1
        else:
            right -= 1
    return count
