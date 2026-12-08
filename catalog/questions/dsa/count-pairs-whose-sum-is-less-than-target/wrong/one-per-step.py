def count_pairs(nums: list[int], target: int) -> int:
    # Wrong on purpose: a step that finds a counting pair adds one, though it settles every pair in the gap.
    values = sorted(nums)
    count = 0
    left, right = 0, len(values) - 1
    while left < right:
        if values[left] + values[right] < target:
            count += 1
            left += 1
        else:
            right -= 1
    return count
