def count_pairs(nums: list[int], target: int) -> int:
    # Wrong on purpose: a sum below the target adds one, though it stands for every partner left has.
    values = sorted(nums)
    count = 0
    left, right = 0, len(values) - 1
    while left < right:
        pair_sum = values[left] + values[right]
        if pair_sum < target:
            count += 1
            left += 1
        else:
            right -= 1
    return count
