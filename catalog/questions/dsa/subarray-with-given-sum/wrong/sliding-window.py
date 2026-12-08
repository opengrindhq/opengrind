def subarray_with_given_sum(nums: list[int], target: int) -> list[int]:
    left = 0
    total = 0
    for right in range(len(nums)):
        total += nums[right]
        while total > target and left <= right:
            total -= nums[left]
            left += 1
        if total == target and left <= right:
            return [left, right]
    return [-1, -1]
