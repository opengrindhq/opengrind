def count_pairs(nums: list[int], target: int) -> int:
    values = sorted(nums)
    count = 0
    left, right = 0, len(values) - 1
    while left < right:
        partners = right - left  # every position after left, up to right
        pair_sum = values[left] + values[right]
        if pair_sum < target:
            # Below the target with the largest partner left, so below it with every partner left.
            count += partners
            left += 1
        else:
            right -= 1
    return count
