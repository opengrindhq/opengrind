def subarray_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: shrinks from the left whenever the sum is above k, as if no number were negative.
    count = 0
    left = 0
    total = 0
    for right, x in enumerate(nums):
        total += x
        while total > k and left <= right:
            total -= nums[left]
            left += 1
        if total == k:
            count += 1
    return count
