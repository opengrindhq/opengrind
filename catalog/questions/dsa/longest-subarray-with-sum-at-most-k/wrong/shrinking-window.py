def longest_subarray_sum_at_most_k(nums: list[int], k: int) -> int:
    # Wrong on purpose: a sliding window that shrinks from the left while its sum is over k.
    best = 0
    left = 0
    total = 0
    for right, x in enumerate(nums):
        total += x
        while total > k and left <= right:
            total -= nums[left]
            left += 1
        best = max(best, right - left + 1)
    return best
