def subarray_with_given_sum(nums: list[int], target: int) -> list[int]:
    left = 0
    total = 0
    for right in range(len(nums)):
        total += nums[right]
        size = right - left + 1
        while total > target and left <= right:
            dropped = nums[left]
            total -= dropped
            left += 1
            size = right - left + 1
        if total == target and size > 0:
            return [left, right]
    return [-1, -1]
