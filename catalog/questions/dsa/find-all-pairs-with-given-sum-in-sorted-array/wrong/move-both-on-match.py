def find_pairs_with_sum(nums: list[int], target: int) -> list[list[int]]:
    # Wrong on purpose: after a match, both ends move, so repeated values are skipped.
    result = []
    left, right = 0, len(nums) - 1
    while left < right:
        low, high = nums[left], nums[right]
        total = low + high
        if total < target:
            left += 1
        elif total > target:
            right -= 1
        else:
            result.append([low, high])
            left += 1
            right -= 1
    return result
